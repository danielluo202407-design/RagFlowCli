#!/bin/bash
# Bash completion script for RagFlowCli
# Installation:
#   1. Copy to /etc/bash_completion.d/ or ~/.bash_completion.d/
#   2. Or source directly: source /path/to/ragflowcli-completion.bash

_ragflowcli_completion() {
    local cur prev words cword
    _init_completion || return

    # Commands
    local commands="dataset document chunk retrieval chat agent config"
    
    # Aliases
    local aliases="s c a dl dc docl"
    
    # Subcommands
    local dataset_subs="list create delete update kg"
    local document_subs="list upload delete parse update download"
    local chunk_subs="list add delete update"
    local retrieval_subs="search"
    local chat_subs="list create complete delete update session"
    local agent_subs="complete"
    local config_subs="show set clear wizard"
    
    # Common options
    local common_opts="--help -h -? --base-url --api-key"
    
    # Command-specific options
    local search_opts="--question --dataset-ids --top-k --highlight --similarity-threshold"
    local list_opts="--page --page-size --name --id --orderby --format --interactive"
    local upload_opts="--dataset-id --files --progress --interactive"
    local create_opts="--name --description --dataset-ids --model"
    local complete_opts="--chat-id --agent-id --message --stream --interactive --model"
    local delete_opts="--ids --dataset-ids --document-ids --progress"

    # Determine completion based on context
    case ${COMP_CWORD} in
        1)
            # Complete base commands and aliases
            COMPREPLY=($(compgen -W "${commands} ${aliases}" -- "${cur}"))
            ;;
        2)
            # Complete subcommands
            case ${COMP_WORDS[1]} in
                dataset)
                    COMPREPLY=($(compgen -W "${dataset_subs}" -- "${cur}"))
                    ;;
                document)
                    COMPREPLY=($(compgen -W "${document_subs}" -- "${cur}"))
                    ;;
                chunk)
                    COMPREPLY=($(compgen -W "${chunk_subs}" -- "${cur}"))
                    ;;
                retrieval)
                    COMPREPLY=($(compgen -W "${retrieval_subs}" -- "${cur}"))
                    ;;
                chat)
                    COMPREPLY=($(compgen -W "${chat_subs}" -- "${cur}"))
                    ;;
                agent)
                    COMPREPLY=($(compgen -W "${agent_subs}" -- "${cur}"))
                    ;;
                config)
                    COMPREPLY=($(compgen -W "${config_subs}" -- "${cur}"))
                    ;;
                s|c|a|dl|dc|docl)
                    # Aliases - complete options
                    COMPREPLY=($(compgen -W "${common_opts}" -- "${cur}"))
                    ;;
            esac
            ;;
        *)
            # Complete options
            local opts="${common_opts}"
            
            # Add command-specific options
            if [[ " ${COMP_WORDS[@]} " =~ " search " ]] || [[ " ${COMP_WORDS[@]} " =~ " s " ]]; then
                opts+=" ${search_opts}"
            fi
            if [[ " ${COMP_WORDS[@]} " =~ " list " ]] || [[ " ${COMP_WORDS[@]} " =~ " dl " ]] || [[ " ${COMP_WORDS[@]} " =~ " docl " ]]; then
                opts+=" ${list_opts}"
            fi
            if [[ " ${COMP_WORDS[@]} " =~ " upload " ]]; then
                opts+=" ${upload_opts}"
            fi
            if [[ " ${COMP_WORDS[@]} " =~ " create " ]] || [[ " ${COMP_WORDS[@]} " =~ " dc " ]]; then
                opts+=" ${create_opts}"
            fi
            if [[ " ${COMP_WORDS[@]} " =~ " complete " ]] || [[ " ${COMP_WORDS[@]} " =~ " c " ]] || [[ " ${COMP_WORDS[@]} " =~ " a " ]]; then
                opts+=" ${complete_opts}"
            fi
            if [[ " ${COMP_WORDS[@]} " =~ " delete " ]]; then
                opts+=" ${delete_opts}"
            fi
            
            COMPREPLY=($(compgen -W "${opts}" -- "${cur}"))
            
            # File completion for --files option
            if [[ "${prev}" == "--files" ]]; then
                _filedir
            fi
            ;;
    esac
}

complete -F _ragflowcli_completion RagFlowCli ragflowcli