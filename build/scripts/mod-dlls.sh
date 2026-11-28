#!/usr/bin/env bash

# copies built mod DLLs to be included in the release

projects=$(dotnet sln release.slnf list | sed -nE 's/^(.*)\/.*\.csproj/\1/p')
for project in $projects
do
    cp --verbose "$project/bin/Release/net6.0/$project.dll" release/Mods/
done
