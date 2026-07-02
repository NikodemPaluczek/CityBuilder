using System.Collections.Generic;
using UnityEngine;

public class CarBlocker : MonoBehaviour
{
    private readonly List<Car> stoppedCars = new List<Car>();

    private bool isBlocking;

    public void SetBlocking(bool value)
    {
        if (isBlocking == value) return;

        isBlocking = value;

        if (!isBlocking)
            ReleaseStoppedCars();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isBlocking) return;

        Car car = other.GetComponentInParent<Car>();

        if (car == null) return;

        StopCar(car);
    }

    private void OnTriggerExit(Collider other)
    {
        Car car = other.GetComponentInParent<Car>();

        if (car == null) return;

        ReleaseCar(car);
    }

    private void StopCar(Car car)
    {
        if (stoppedCars.Contains(car)) return;

        stoppedCars.Add(car);
        car.StopForBlocker();
    }

    private void ReleaseCar(Car car)
    {
        if (!stoppedCars.Contains(car)) return;

        stoppedCars.Remove(car);
        car.ResumeFromBlocker();
    }

    private void ReleaseStoppedCars()
    {
        for (int i = stoppedCars.Count - 1; i >= 0; i--)
        {
            if (stoppedCars[i] == null)
            {
                stoppedCars.RemoveAt(i);
                continue;
            }

            stoppedCars[i].ResumeFromBlocker();
            stoppedCars.RemoveAt(i);
        }
    }

    private void OnDisable()
    {
        ReleaseStoppedCars();
    }
}