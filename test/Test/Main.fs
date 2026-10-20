module Test_Main_FFI

// Test.Main runs its assertion suite through runAff_. An assertion failure is
// reported from an Aff worker, so throwing there cannot terminate the entry
// point. Publish the failure through the process exit code instead.
let setExitCode (code: obj) =
    box (fun (_: obj) ->
        System.Environment.ExitCode <- unbox<int> code
        box ())
