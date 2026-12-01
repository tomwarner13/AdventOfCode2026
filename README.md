https://adventofcode.com

cloning and setting up template:

- pull
- replace all year strings in file contents: `find . -type f -exec sed -i 's/3000/2026/g' {} +`
- replace all year strings in file names: `find . -type f -name '*3000*' -execdir bash -c 'for f; do mv -- "$f" "${f//3000/2026}"; done' _ {} +`
