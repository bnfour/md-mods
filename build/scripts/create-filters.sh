#!/usr/bin/env bash

# A script to create solution filters to not build some projects (Experimental, Tests in Release config)
# at runtime by removing those specifically instead of maintaining actual files listing all other projects.

# start with a filter that copies the solution
# `new slnf` can only create a blank, so we just feed it the solution's contents
dotnet new slnf --parent-solution Bnfour.MuseDashMods.slnx --name debug
# tail is used to skip the two-line header
dotnet sln Bnfour.MuseDashMods.slnx list | tail -n +3\
    | xargs dotnet sln debug.slnf add

# then remove the projects we don't need to build
dotnet sln debug.slnf remove Experimental/Experimental.csproj

# create a copy to also remove tests project
cp debug.slnf release.slnf
dotnet sln release.slnf remove Tests/Tests.csproj
