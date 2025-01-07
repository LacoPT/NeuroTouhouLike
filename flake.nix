{
  description = "Description for the project";

  inputs = {
    flake-parts.url = "github:hercules-ci/flake-parts";
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
  };

  outputs = inputs@{ flake-parts, ... }:
    flake-parts.lib.mkFlake { inherit inputs; } {
      systems = [ "x86_64-linux" "aarch64-linux" "aarch64-darwin" "x86_64-darwin" ];
      perSystem = { config, self', inputs', pkgs, system, ... }: {
        packages.default = pkgs.buildDotnetModule rec {
          pname = "NeuroTouhouLike";
          version = "0.1.0";

          src = ./.;
          nugetDeps = ./nuget-deps.json;

          buildInputs = with pkgs; [
            lint-staged
            husky
          ];

          runtimeDeps = with pkgs; [
            libGL
            xorg.libX11
          ];
        };
      };
    };
}
