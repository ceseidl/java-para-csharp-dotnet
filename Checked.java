import java.io.FileReader;

public class Checked {
    static void load() {
        new FileReader("missing.txt");
    }

    public static void main(String[] args) {
        load();
    }
}
