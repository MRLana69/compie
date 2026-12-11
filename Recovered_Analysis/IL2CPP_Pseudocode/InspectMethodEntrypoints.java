import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import java.io.BufferedReader;
import java.io.FileReader;
import java.io.PrintWriter;

public class InspectMethodEntrypoints extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) throw new IllegalArgumentException("Usage: manifest.tsv output.tsv");
        try (BufferedReader input = new BufferedReader(new FileReader(args[0]));
             PrintWriter out = new PrintWriter(args[1])) {
            out.println("rva\tmethod\texact_entry\tentry_point\tfunction_name\tbody_min\tbody_max");
            String line;
            while ((line = input.readLine()) != null) {
                if (line.isBlank() || line.startsWith("#")) continue;
                String[] f = line.split("\\t", 3);
                Address a = currentProgram.getAddressFactory().getDefaultAddressSpace()
                    .getAddress(Long.parseLong(f[0].trim().replaceFirst("^0[xX]", ""), 16));
                Function fn = currentProgram.getFunctionManager().getFunctionAt(a);
                if (fn == null) fn = getFunctionContaining(a);
                if (fn == null) {
                    out.println(f[0] + "\t" + f[1] + "\tNO_FUNCTION\t-\t-\t-\t-");
                } else {
                    out.println(f[0] + "\t" + f[1] + "\t" + fn.getEntryPoint().equals(a) + "\t" +
                        fn.getEntryPoint() + "\t" + fn.getName() + "\t" +
                        fn.getBody().getMinAddress() + "\t" + fn.getBody().getMaxAddress());
                }
            }
        }
    }
}
