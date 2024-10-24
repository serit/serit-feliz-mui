{
  sources ? import ./npins,
  system ? builtins.currentSystem,
  pkgs ?
    import sources.nixpkgs {
      inherit system;
      config = {};
      overlays = [];
    },
}: {
  shell = pkgs.mkShell {
    name = "mui";
    nativeBuildInputs = with pkgs; [
      # fsautocomplete
      dotnet-sdk_8
      nodejs_20
      pnpm
      npins
    ];

    DOTNET_ROOT = "${pkgs.dotnet-sdk_8}";
    DOTNET_CLI_TELEMETRY_OPTOUT = "true";
    VITE_PLUGIN_FABLE_DEBUG = 0;
  };
}

