// See https://aka.ms/new-console-template for more information
using DecoratorPattern.AbstractDecorator;
using DecoratorPattern.BaseComponent;
using DecoratorPattern.ConcreteComponents;
using DecoratorPattern.ConcreteDecorator;

Console.WriteLine("Car Shopping Happy Shopping!!!!!!");

ICar car = new EconomyCar();

// Wrap with Basic Accessories or Decorate with Basic Accessories
CarAccessoriesDecorator carAccessoriesDecorator = new BasicAccessories(car);

// Wrap the Basic Accessories of Economy Car to Advanced Accessories
carAccessoriesDecorator = new AdvancedAccessories(carAccessoriesDecorator);

Console.WriteLine(" Car Details: "+carAccessoriesDecorator.GetDescription());
Console.WriteLine(" Car Cost: "+carAccessoriesDecorator.GetCost());


ICar deluxeCar = new DeluxeCar();

// Wrap with Basic Accessories or Decorate with Basic Accessories
CarAccessoriesDecorator dCarAccessoriesDecorator = new BasicAccessories(deluxeCar);

// Wrap the Basic Accessories of Deluxe Car to Advanced Accessories
dCarAccessoriesDecorator = new AdvancedAccessories(dCarAccessoriesDecorator);

// Wrap the Basic Accessories of Deluxe Car to Sports Accessories
dCarAccessoriesDecorator = new SportsAccessories(dCarAccessoriesDecorator);

Console.WriteLine(" Car Details: " + dCarAccessoriesDecorator.GetDescription());
Console.WriteLine(" Car Cost: " + dCarAccessoriesDecorator.GetCost());

ICar luxuryCar = new LuxuryCar();

// Wrap with Basic Accessories or Decorate with Basic Accessories
CarAccessoriesDecorator lCarAccessoriesDecorator =new AdvancedAccessories(luxuryCar);

// Wrap the Basic Accessories of Luxury Car to Sports Accessories
lCarAccessoriesDecorator = new SportsAccessories(lCarAccessoriesDecorator);
Console.WriteLine(" Car Details: " + lCarAccessoriesDecorator.GetDescription());
Console.WriteLine(" Car Cost: " + lCarAccessoriesDecorator.GetCost());