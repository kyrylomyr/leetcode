using FluentAssertions;
using NUnit.Framework;

namespace AnimalShelter;

[TestFixture]
public class Tests
{
    [Test]
    public void TakeHome_When_shelter_is_empty_Should_return_null()
    {
        var shelter = new AnimalShelter();

        shelter.TakeHome<Dog>().Should().BeNull();
        shelter.TakeHome<Cat>().Should().BeNull();
        shelter.TakeHome<Animal>().Should().BeNull();
    }

    [Test]
    public void TakeHome_When_shelter_has_only_dogs_Should_return_dog()
    {
        var shelter = new AnimalShelter();

        shelter.Register(new Dog("Fido"));

        shelter.TakeHome<Dog>().Should().BeEquivalentTo(new Dog("Fido"));
        shelter.TakeHome<Cat>().Should().BeNull();
    }

    [Test]
    public void TakeHome_When_shelter_has_multiple_cats_Should_return_oldest()
    {
        var shelter = new AnimalShelter();

        shelter.Register(new Cat("Fido"));
        shelter.Register(new Cat("Milo"));
        shelter.Register(new Cat("Mimi"));

        shelter.TakeHome<Dog>().Should().BeNull();
        shelter.TakeHome<Cat>().Should().BeEquivalentTo(new Cat("Fido"));
        shelter.TakeHome<Cat>().Should().BeEquivalentTo(new Cat("Milo"));
        shelter.TakeHome<Cat>().Should().BeEquivalentTo(new Cat("Mimi"));
    }

    [Test]
    public void TakeHome_When_shelter_has_different_animals_Should_return_oldest()
    {
        var shelter = new AnimalShelter();

        shelter.Register(new Dog("Fido"));
        shelter.Register(new Cat("Milo"));
        shelter.Register(new Dog("Mimi"));

        shelter.TakeHome<Animal>().Should().BeEquivalentTo(new Dog("Fido"));
        shelter.TakeHome<Dog>().Should().BeEquivalentTo(new Dog("Mimi"));
        shelter.TakeHome<Cat>().Should().BeEquivalentTo(new Cat("Milo"));
    }
}