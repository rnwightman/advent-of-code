import java.util.Scanner;

public class D03P1 {
    public static void main(String[] args) {
        var totalJoltage = 0;

        var scanner = new Scanner(System.in);
        while (scanner.hasNext()) {
            var bank = scanner.next();

            var joltage = calculateJoltage(bank);
            System.err.println("Bank: " + bank + " -> " + joltage);

            totalJoltage += joltage;
        }

        System.out.println("Joltage: " + totalJoltage);
    }

    static Integer calculateJoltage(String bank) {
        var length = bank.length();
        Integer maxJoltage = 0;
        Integer b1, b2;

        for (var i = 0; i < length - 1; i++) {
            b1 = Integer.parseInt(bank.substring(i, i+1));
            for (var j = i + 1; j < length; j++) {
                b2 = Integer.parseInt(bank.substring(j, j+1));

                var joltage = (b1 * 10) + b2;

                maxJoltage = Math.max(maxJoltage, joltage);
            }
        }

        return maxJoltage;
    }
}