// The Sharpurs native backend uses Test/Main.fs. The JavaScript file is
// required by the PureScript frontend's foreign-import check and is not used by
// the .NET runtime.
export const setExitCode = code => () => {
  process.exitCode = code;
};
