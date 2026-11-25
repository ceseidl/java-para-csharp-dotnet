import java.util.ArrayList;

class Point {
    int x;
    Point(int x) { this.x = x; }
}

public class Copy {
    public static void main(String[] args) {
        var points = new ArrayList<Point>();
        points.add(new Point(1));
        var p = points.get(0);
        p.x = 5;
        System.out.println(points.get(0).x);
    }
}
