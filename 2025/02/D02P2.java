import java.math.BigInteger;
import java.util.Scanner;

public class D02P2 {
    static Boolean isRepeatedSequence(String input, String sequence) {
        var inputLen = input.length();
        var sequenceLen = sequence.length();
        if (sequenceLen >= inputLen || inputLen % sequenceLen != 0) {
            return false;
        }

        for (var offset = sequenceLen; offset + sequenceLen <= inputLen; offset += sequenceLen) {
            var other = input.substring(offset, offset + sequenceLen);
            if (!sequence.equals((other))) {
                return false;
            }
        }

        return true;
    }

    static Boolean isValidId(Long value) {
        var str = value.toString();
        var len = str.length();

        for (var seqLength = 1; seqLength <= len / 2; seqLength += 1) {
            // If not divisible by sequence cannot match
            if (len % seqLength != 0) {
                continue;
            }

            // Identify sequence
            var sequence = str.substring(0, seqLength);
            if (isRepeatedSequence(str, sequence)) {
                System.err.println("Identified repeated sequence, " + sequence + ", in string " + str);
                return false;
            }
        }
        return true;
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
