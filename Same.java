import java.util.List;

public class Same {
    public static void main(String[] args) {
        var numbers = List.of(1, 2, 3, 4, 5, 6);
        var result = numbers.stream()
                .filter(n -> n % 2 == 0)
                .map(n -> n * n)
                .toList();
        System.out.println(result);
    }
}
