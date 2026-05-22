import os
import re

directory = "/Users/krishnaketanvaria/Desktop/Training Sessions/C#/Library Management/LibManageFEApplication/Menus"

heading_pattern = re.compile(r'Console\.WriteLine\(\s*([$]?"[^"]*=====[^"]*=====[^"]*")\s*\);', re.DOTALL)
error_pattern = re.compile(r'Console\.WriteLine\(\s*([$]?"[^"]*(?:[Ee]rror|[Ii]nvalid|[Dd]enied|[Ff]ailed|not found|exceed)[^"]*"(?:\s*\+\s*[a-zA-Z0-9_\.]*)?)\s*\);', re.DOTALL)
success_pattern = re.compile(r'Console\.WriteLine\(\s*([$]?"[^"]*(?:[Ss]uccess(?:fully)?|Welcome)[^"]*"(?:\s*\+\s*[a-zA-Z0-9_\.]*)?)\s*\);', re.DOTALL)

# Handle multi-line strings like $"..." + $"..."
multi_line_success_pattern = re.compile(r'Console\.WriteLine\(\s*([$]?"[^"]*[Ss]uccessfully[^"]*"[^)]*)\);', re.DOTALL)
multi_line_error_pattern = re.compile(r'Console\.WriteLine\(\s*([$]?"[^"]*[Ee]rror[^"]*"[^)]*)\);', re.DOTALL)


for filename in os.listdir(directory):
    if filename.endswith(".cs"):
        path = os.path.join(directory, filename)
        with open(path, 'r') as f:
            content = f.read()

        # Add using statement if not present
        if "using LibManageFEApplication.Helpers;" not in content:
            content = content.replace("namespace LibManageFEApplication.Menus", "using LibManageFEApplication.Helpers;\n\nnamespace LibManageFEApplication.Menus")

        content = heading_pattern.sub(r'ConsoleHelper.PrintHeading(\1);', content)
        content = error_pattern.sub(r'ConsoleHelper.PrintError(\1);', content)
        content = success_pattern.sub(r'ConsoleHelper.PrintSuccess(\1);', content)
        
        # some fallbacks for multiline
        content = multi_line_success_pattern.sub(r'ConsoleHelper.PrintSuccess(\1);', content)
        content = multi_line_error_pattern.sub(r'ConsoleHelper.PrintError(\1);', content)
        
        # manual replaces for known missed lines
        content = content.replace('Console.WriteLine("Invalid input. Please enter a number.");', 'ConsoleHelper.PrintError("Invalid input. Please enter a number.");')
        content = content.replace('Console.WriteLine("Amount exceeds pending fine");', 'ConsoleHelper.PrintError("Amount exceeds pending fine");')
        
        with open(path, 'w') as f:
            f.write(content)

print("Done")
