https://adventofcode.com

cloning and setting up template:

- pull
- replace all year strings in file contents: `find . -type f -exec sed -i 's/2026/2026/g' {} +`
- replace all year strings in file names: `find . -type f -name '*2026*' -execdir bash -c 'for f; do mv -- "$f" "${f//2026/2026}"; done' _ {} +`
- (sigh) add all text input files to local git exclusions so that the .gitignore will actually ignore them: `git ls-files '**/**.txt' | xargs git update-index --skip-worktree`
