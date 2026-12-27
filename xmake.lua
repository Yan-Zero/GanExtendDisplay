set_project("GanExtendDisplay")
set_version("1.0.0")

add_rules("mode.debug", "mode.release")

option("elin_dir")
    set_default("")
    set_showmenu(true)
    set_description("Path to Elin game installation directory (auto-detected if empty)")
option_end()

target("GanExtendDisplay")
    set_kind("phony")
    add_options("elin_dir")

    on_build(function (target)
        import("lib.detect.find_tool")

        local function detect_elin_dir()
            local opt = get_config("elin_dir")
            if opt and #opt > 0 then
                return opt
            end
            local env = os.getenv("ELIN_DIR")
            if env and #env > 0 and os.isdir(env) then
                return env
            end
            local candidates = {
                [[F:\Program Files (x86)\Steam\steamapps\common\Elin]],
                [[C:\Program Files (x86)\Steam\steamapps\common\Elin]],
                [[D:\SteamLibrary\steamapps\common\Elin]],
                [[E:\SteamLibrary\steamapps\common\Elin]],
                [[G:\SteamLibrary\steamapps\common\Elin]],
            }
            for _, dir in ipairs(candidates) do
                if os.isfile(path.join(dir, "Elin_Data", "Managed", "Elin.dll")) then
                    return dir
                end
            end
            return nil
        end

        local function find_build_tool()
            local found = find_tool("dotnet")
            if found then
                return "dotnet", found.program
            end
            local dotnet_default = [[C:\Program Files\dotnet\dotnet.exe]]
            if os.isfile(dotnet_default) then
                return "dotnet", dotnet_default
            end
            local msbuild_candidates = {
                [[C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe]],
                [[C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe]],
            }
            for _, bin in ipairs(msbuild_candidates) do
                if os.isfile(bin) then
                    return "msbuild", bin
                end
            end
            raise("Neither dotnet SDK nor Visual Studio MSBuild was found.")
        end

        local elin_dir = detect_elin_dir()
        assert(elin_dir and os.isfile(path.join(elin_dir, "Elin_Data", "Managed", "Elin.dll")),
            "Elin directory not found! Run: xmake f --elin_dir=\"<path-to-Elin>\"")

        local kind, tool = find_build_tool()
        local cfg = is_mode("debug") and "Debug" or "Release"
        local csproj = path.join(os.projectdir(), "GanExtendDisplay.csproj")

        print("Building GanExtendDisplay (%s) with %s", cfg, kind)
        print("ElinDir: %s", elin_dir)

        if kind == "dotnet" then
            os.execv(tool, {
                "build", csproj,
                "-c", cfg,
                "-p:ElinDir=" .. elin_dir,
                "--nologo"
            })
        else
            os.execv(tool, {
                csproj,
                "/t:Restore;Build",
                "/p:Configuration=" .. cfg,
                "/p:ElinDir=" .. elin_dir,
                "/nologo"
            })
        end
    end)

    on_clean(function (target)
        os.tryrm(path.join(os.projectdir(), "build"))
    end)

    on_install(function (target)
        local cfg = is_mode("debug") and "Debug" or "Release"
        local out_dir = path.join(os.projectdir(), "build", cfg, "GanExtendDisplay")
        local dst_dir = path.join(target:installdir(), "GanExtendDisplay")
        assert(os.isfile(path.join(out_dir, "GanExtendDisplay.dll")),
            "Build output not found. Run `xmake` first.")
        os.mkdir(dst_dir)
        os.cp(path.join(out_dir, "GanExtendDisplay.dll"), dst_dir)
        os.cp(path.join(out_dir, "package.xml"), dst_dir)
        if is_mode("debug") and os.isfile(path.join(out_dir, "GanExtendDisplay.pdb")) then
            os.cp(path.join(out_dir, "GanExtendDisplay.pdb"), dst_dir)
        end
        print("Installed GanExtendDisplay -> %s", dst_dir)
    end)
target_end()

task("deploy")
    set_category("plugin")
    set_menu {
        usage = "xmake deploy",
        description = "Deploy built GanExtendDisplay mod directly into Elin/Package/GanExtendDisplay"
    }
    on_run(function ()
        import("core.project.config")
        config.load()

        local elin_dir = config.get("elin_dir")
        if not elin_dir or #elin_dir == 0 then
            elin_dir = os.getenv("ELIN_DIR")
        end
        if not elin_dir or #elin_dir == 0 or not os.isdir(elin_dir) then
            for _, dir in ipairs({
                [[F:\Program Files (x86)\Steam\steamapps\common\Elin]],
                [[C:\Program Files (x86)\Steam\steamapps\common\Elin]],
                [[D:\SteamLibrary\steamapps\common\Elin]],
                [[E:\SteamLibrary\steamapps\common\Elin]],
                [[G:\SteamLibrary\steamapps\common\Elin]],
            }) do
                if os.isfile(path.join(dir, "Elin_Data", "Managed", "Elin.dll")) then
                    elin_dir = dir
                    break
                end
            end
        end
        assert(elin_dir and os.isfile(path.join(elin_dir, "Elin_Data", "Managed", "Elin.dll")),
            "Elin directory not found! Run: xmake f --elin_dir=\"<path-to-Elin>\"")

        local cfg = (config.get("mode") == "debug") and "Debug" or "Release"
        local out_dir = path.join(os.projectdir(), "build", cfg, "GanExtendDisplay")
        assert(os.isfile(path.join(out_dir, "GanExtendDisplay.dll")),
            "Build output not found. Run `xmake` first.")
        local dst_dir = path.join(elin_dir, "Package", "GanExtendDisplay")
        os.mkdir(dst_dir)
        os.cp(path.join(out_dir, "GanExtendDisplay.dll"), dst_dir)
        os.cp(path.join(out_dir, "package.xml"), dst_dir)
        print("Deployed GanExtendDisplay (%s) -> %s", cfg, dst_dir)
    end)
task_end()
