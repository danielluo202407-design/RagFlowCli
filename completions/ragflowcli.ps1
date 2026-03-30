# PowerShell completion script for RagFlowCli
# Usage: Source this file in your PowerShell profile
# Example: . E:\path\to\RagFlowCli\completions\ragflowcli.ps1

Register-ArgumentCompleter -Native -CommandName 'RagFlowCli' -ScriptBlock {
    param($wordToComplete, $commandAst, $cursorPosition)

    # Get the current command line up to cursor
    $commandLine = $commandAst.ToString()
    
    # Parse the command
    $tokens = $commandLine.Split(' ', [StringSplitOptions]::RemoveEmptyEntries)
    
    # Base commands
    $commands = @(
        'dataset',
        'document',
        'chunk',
        'retrieval',
        'chat',
        'agent',
        'config'
    )
    
    # Aliases
    $aliases = @{
        's' = 'retrieval search'
        'c' = 'chat complete'
        'a' = 'agent complete'
        'dl' = 'dataset list'
        'dc' = 'dataset create'
        'docl' = 'document list'
    }
    
    # Subcommands
    $subcommands = @{
        'dataset' = @('list', 'create', 'delete', 'update', 'kg')
        'document' = @('list', 'upload', 'delete', 'parse', 'update', 'download')
        'chunk' = @('list', 'add', 'delete', 'update')
        'retrieval' = @('search')
        'chat' = @('list', 'create', 'complete', 'delete', 'update', 'session')
        'agent' = @('complete')
        'config' = @('show', 'set', 'clear', 'wizard')
    }
    
    # Common options
    $commonOptions = @('--help', '-h', '-?', '--base-url', '--api-key')
    
    $completions = @()
    
    if ($tokens.Count -le 1) {
        # Complete base commands
        $completions = $commands + $aliases.Keys
    }
    elseif ($tokens.Count -eq 2) {
        # Complete subcommands
        $baseCommand = $tokens[1]
        if ($subcommands.ContainsKey($baseCommand)) {
            $completions = $subcommands[$baseCommand]
        }
        elseif ($aliases.ContainsKey($baseCommand)) {
            # Alias points to a specific command, show options
            $completions = $commonOptions
        }
    }
    else {
        # Complete options based on command
        $completions = $commonOptions
        
        # Add command-specific options
        if ($tokens -contains 'search' -or $tokens -contains 's') {
            $completions += @('--question', '--dataset-ids', '--top-k', '--highlight', '--similarity-threshold')
        }
        elseif ($tokens -contains 'list') {
            $completions += @('--page', '--page-size', '--name', '--id', '--orderby', '--format')
        }
        elseif ($tokens -contains 'upload') {
            $completions += @('--dataset-id', '--files', '--progress', '--interactive')
        }
        elseif ($tokens -contains 'create') {
            $completions += @('--name', '--description', '--dataset-ids', '--model')
        }
        elseif ($tokens -contains 'complete') {
            $completions += @('--chat-id', '--agent-id', '--message', '--stream', '--interactive', '--model')
        }
        elseif ($tokens -contains 'delete') {
            $completions += @('--ids', '--dataset-ids', '--document-ids', '--progress')
        }
    }
    
    # Filter by word to complete
    if ($wordToComplete) {
        $completions = $completions | Where-Object { $_ -like "$wordToComplete*" }
    }
    
    # Return completions
    $completions | ForEach-Object {
        [System.Management.Automation.CompletionResult]::new($_, $_, 'ParameterValue', $_)
    }
}