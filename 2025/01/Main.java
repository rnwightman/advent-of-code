import java.util.Scanner;

public class Main {
  static final int Size = 100;

  public static void main(String[] args) {
    int position = 50;
    int password = 0;

    System.out.println("The dial starts by pointing at " + position);

    Scanner scanner = new Scanner(System.in);
    while (scanner.hasNextLine()) {
      String line = scanner.nextLine();

      int direction = line.charAt(0) == 'L' ? -1 : 1;
      int distance = Integer.parseInt(line.substring(1));
      int offset = direction * distance;
      position = (position + offset) % Size;
      if (position < 0) {
        position = Size + position;
      }
     
      System.out.println("The dial is rotated " + line + " to point at " + position);

      if (position == 0) {
        password = password + 1;
      }
    }

    System.out.println("Password: " + password);
  }
}
