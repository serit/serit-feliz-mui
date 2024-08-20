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
      dotnetCorePackages.sdk_8_0_3xx
      nodejs_20
      pnpm
      npins
    ];

    DOTNET_ROOT = "${pkgs.dotnetCorePackages.sdk_8_0_3xx}";
    DOTNET_CLI_TELEMETRY_OPTOUT = "true";
    VITE_PLUGIN_FABLE_DEBUG=0;

    shellHook = ''
      set -a; source .env; set +a
    '';
  };
}

