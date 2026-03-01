using KNN.Helpers;
using KNN.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace KNN.Helpers
{
    
    public static class KNN
    {
        private static List<Car> GetData()
        {
            using (KnnContext context = new KnnContext())
            {
                var cars = context.Cars.ToList();

                //Databasayi testavorvox tvyalnery skzbnakan tesqia berum
                var testingCars = from car in cars 
                                  where car.Id == 9 || car.Id == 10
                                  select car;

                foreach (var car in testingCars)
                {
                   car.TypeOfClass = "Unknown";
                }

                context.SaveChanges();
                return cars;
            }
        }

        private static (List<CarModel>, List<CarModel>) CarModelConstructing(List<Car> cars)
        {
            List<CarModel> trainingData = new List<CarModel>();
            List<CarModel> testingData = new List<CarModel>();

            foreach (var car in cars)
            {
                CarModel tempCar = new CarModel();
                tempCar.Id = car.Id;
                //if (0 < car.EngineVolume && car.EngineVolume < 1)
                //    tempCar.EngineVolume = 1;
                //else if (1 <= car.EngineVolume && car.EngineVolume < 2)
                //    tempCar.EngineVolume = 2;
                //else if (2 <= car.EngineVolume && car.EngineVolume < 3)
                //    tempCar.EngineVolume = 3;
                //else if (3 <= car.EngineVolume && car.EngineVolume < 4)
                //    tempCar.EngineVolume = 4;
                //else if (4 <= car.EngineVolume && car.EngineVolume < 5)
                //    tempCar.EngineVolume = 5;
                //else
                //    tempCar.EngineVolume = 6;


                //if (0 < car.HorsePower && car.HorsePower < 100)
                //    tempCar.HorsePower = 2;
                //else if (100 <= car.HorsePower && car.HorsePower < 200)
                //    tempCar.HorsePower = 3;
                //else if (200 <= car.HorsePower && car.HorsePower < 300)
                //    tempCar.HorsePower = 4;
                //else if (300 <= car.HorsePower && car.HorsePower < 400)
                //    tempCar.HorsePower = 5;
                //else
                //    tempCar.HorsePower = 6;


                //if (0 < car.FuelConsumption && car.FuelConsumption < 5)
                //    tempCar.FuelConsumption = 1;
                //else if (5 <= car.FuelConsumption && car.FuelConsumption < 10)
                //    tempCar.FuelConsumption = 2;
                //else if (10 <= car.FuelConsumption && car.FuelConsumption < 15)
                //    tempCar.FuelConsumption = 3;
                //else if (15 <= car.FuelConsumption && car.FuelConsumption < 20)
                //    tempCar.FuelConsumption = 4;
                //else if (20 <= car.FuelConsumption && car.FuelConsumption < 25)
                //    tempCar.FuelConsumption = 5;
                //else
                //    tempCar.FuelConsumption = 6;

                tempCar.FuelConsumption = (double)car.FuelConsumption;
                tempCar.HorsePower = (double)car.HorsePower;
                tempCar.EngineVolume = (double)car.EngineVolume;
                switch (car.Maintenance)
                {
                    case "Cheap":
                        tempCar.Maintenance = 1; break;
                    case "Doable":
                        tempCar.Maintenance = 2; break;
                    case "Expensive":
                        tempCar.Maintenance = 3; break;
                }


                switch (car.TypeOfClass)
                {
                    case "Unreliable":
                        tempCar.TypeOfClass = 0;
                        trainingData.Add(tempCar);
                        break;
                    case "Average":
                        tempCar.TypeOfClass = 1;
                        trainingData.Add(tempCar);
                        break;
                    case "Reliable":
                        tempCar.TypeOfClass = 2;
                        trainingData.Add(tempCar);
                        break;
                    case "Unknown":
                        tempCar.TypeOfClass = 3;
                        testingData.Add(tempCar);
                        break;
                }
            }

            return (trainingData, testingData);
        }
        public static void Implementation(int k)
        {
            List<Car> cars = GetData();

            var (trainingData, testingData) = CarModelConstructing(cars);

            List<List<TrainingInfo>> allDistances = KNNPredictorLogic.GetEuclideanDistance(trainingData, testingData);
            
            List<List<TrainingInfo>> topKNeighbors = KNNPredictorLogic.SelectNeighbors(k, allDistances);
            
            List<CarModel> newCarModels = KNNPredictorLogic.PredictionFunk(topKNeighbors, testingData);

            using(KnnContext context = new KnnContext())
            {
                var newCarIds = newCarModels.Select(m => m.Id).ToList();

                var cars1 = context.Cars
                    .Where(x => newCarIds.Contains(x.Id))
                    .ToList();


                for (int i = 0; i < testingData.Count; i++) 
                {
                    var car = testingData[i];
                    
                    car.TypeOfClass = newCarModels.Where(x => x.Id == car.Id).Select(x => x.TypeOfClass).First();

                    var newCar = cars1[i];

                    switch (car.TypeOfClass)
                    {
                        case 0:
                            newCar.TypeOfClass = "Unreliable";
                            break;
                        case 1:
                            newCar.TypeOfClass = "Average";
                            break;
                        case 2:
                            newCar.TypeOfClass = "Reliable";
                            break;
                         
                    }
                }

                context.SaveChanges();

                foreach(var car in cars1)
                {
                    Console.WriteLine($"{car.Id} | {car.TypeOfClass}");
                }
            }
        }
    }
}

public static class KNNPredictorLogic
{
    
    internal static List<List<TrainingInfo>> GetEuclideanDistance(List<CarModel> trainingData, List<CarModel> testingData)
    {
        List<List<TrainingInfo>> allDistances = new List<List<TrainingInfo>>();

        foreach (var testing in testingData)
        {
            List<TrainingInfo> tempDistances = new List<TrainingInfo>();

            foreach (var training in trainingData)
            {
                TrainingInfo tempTrainingInfo = new TrainingInfo
                {
                    TrainingModel = training,
                    Distance = Math.Sqrt(
                        Math.Pow(training.Maintenance - testing.Maintenance, 2) +
                        Math.Pow(training.FuelConsumption - testing.FuelConsumption, 2) +
                        Math.Pow(training.HorsePower - testing.HorsePower, 2) +
                        Math.Pow(training.EngineVolume - testing.EngineVolume, 2)
                    )
                };

                tempDistances.Add(tempTrainingInfo);
            }

            tempDistances.Sort((a, b) => a.Distance.CompareTo(b.Distance));

            allDistances.Add(tempDistances);
        }

        return allDistances;
    }
    
    internal static List<List<TrainingInfo>> SelectNeighbors(int k, List<List<TrainingInfo>> allDistances)
    {
        List<List<TrainingInfo>> topKNeighbors = new List<List<TrainingInfo>>();

        foreach (var distances in allDistances)
        {
            topKNeighbors.Add(distances.GetRange(0, Math.Min(k, distances.Count)));
        }

        return topKNeighbors;
    }

    internal static List<CarModel> PredictionFunk(List<List<TrainingInfo>> topKNeighbors,List<CarModel> testingModels)
    {
        List<CarModel> resultModels = new List<CarModel>();

        for (int i = 0; i < testingModels.Count; i++)
        {
            var testingCar = testingModels[i];
            var neighbors = topKNeighbors[i];

            var mostFrequentClass = neighbors
                .GroupBy(x => x.TrainingModel.TypeOfClass)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            testingCar.TypeOfClass = mostFrequentClass;

            resultModels.Add(testingCar);
        }

        return resultModels;
    }

    internal static void ClassificationAccuracy()
    {

    }


}

