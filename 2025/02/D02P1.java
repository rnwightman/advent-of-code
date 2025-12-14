import java.math.BigInteger;
import java.util.Scanner;

public class D02P1 {
    static Boolean isValidId(Long value) {
        var str = value.toString();
        var len = str.length();
        if (len % 2 != 0) {
            return true;
        }

        var prefix = str.substring(0, len / 2);
        var suffix = str.substring(len / 2);
        return !prefix.equals(suffix);
    }

    public static void main(String[] args) {
        var answer = BigInteger.valueOf(0);

        var scanner = new Scanner(System.in);
        scanner.useDelimiter("[,\n]");

        System.err.println("Scanning input...");

        while (scanner.hasNext()) {
            var idRange = scanner.next();
            var parts = idRange.split("-");

            var from = Long.parseUnsignedLong(parts[0]);
            var to = Long.parseUnsignedLong(parts[1]);

            for (var value = from; value <= to; value = value + 1) {
                var valid = isValidId(value);
                if (!valid) {
                    System.err.println("Invalid ID: " + value);
                    answer = answer.add(BigInteger.valueOf(value));
                }
            }
        }

        System.out.println("Sum of invalid IDs: " + answer);
    }
}
