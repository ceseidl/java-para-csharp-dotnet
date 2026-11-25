class Animal {
    String speak() { return "..."; }
}

class Dog extends Animal {
    String speak() { return "Woof"; }
}

public class Virtual {
    public static void main(String[] args) {
        Animal pet = new Dog();
        System.out.println(pet.speak());
    }
}
