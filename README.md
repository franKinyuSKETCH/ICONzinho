# ICONzinho

Turn images into Windows `.ico` files from the right-click menu. By **frankinyu_SKETCH**.

**[English](#english)** · **[Português](#português)**

---

## English

Select one or more images, right-click, choose **Create icon (.ico)**. The icon appears next to the images. There is no window to fill in and nothing stays running in the background.

### What it does

- Reads **PNG, JPG/JPEG, WebP, SVG, BMP, GIF and Mac icons (ICNS)**.
- Generates every size Windows asks for: 16, 20, 24, 32, 40, 48, 64, 96, 128 and 256.
- Scales down smoothly, without jagged edges.
- Keeps transparency.
- Joins several `.ico` files into an icon library (`.dll`).
- Extracts the icons of programs and libraries (`.exe`, `.dll`) as `.ico`.
- Never stretches: a non-square image is fitted and centered on a transparent square.
- Never enlarges: an icon made from a 100×100 image has no 128 or 256.
- Never overwrites: if `logo.ico` exists, it creates `logo (2).ico`.

### Install

Run `ICONzinho-Setup.exe` and pick English or Portuguese. It installs for your user only, in `%LOCALAPPDATA%\Programs\ICONzinho`.

You choose where the item appears:

| Option | What it needs |
|---|---|
| Classic menu only | Nothing. On Windows 11 the item is under *Show more options*, or Shift + right-click |
| New Windows 11 menu only | Windows 11, 64-bit, and administrator permission once, when installing |
| Both menus | Same as above |

The new menu only accepts commands from an MSIX package. Ours is **not digitally signed**, and Windows only installs an unsigned package with administrator permission. No certificate is added to your computer. If that step is refused, the classic menu still works. To change the menus later, run the installer again.

- **SmartScreen:** the files are not digitally signed, so Windows may warn you. Choose *More info > Run anyway*.
- **Uninstall:** *Settings > Apps > Installed apps*. Or run `ICONzinho-Setup.exe` again: it detects the installation and offers to reinstall or uninstall. Your icons are kept.
- **Silent install:** `ICONzinho-Setup.exe /S /lang=en` (or `/lang=pt`), with `/menu=classic`, `/menu=new` or `/menu=both`; classic is the default. `/nopath` leaves the PATH alone. To remove: `/S /uninstall`.
- **Without installing:** drop images onto `ICONzinho.exe`.

### Tips and special cases

#### Your own art at each size

Name each file with its size, select them all and convert:

```
512.png  256.png  128.png  64.png  48.png  32.png  16.png   →  one icon, named after the folder
```

- Your images go in **untouched**, pixel by pixel. Useful when you drew or exported each size by hand.
- Sizes you did not provide are generated from the largest image.
- Images above 256 are only used as that source, because 256 is the largest size in an `.ico`.
- You do not need all of them: `512.png` and `16.png` are enough.

#### Names that are grouped

Files in the same folder with the same name, apart from the size, become one icon:

| Selected files | Result |
|---|---|
| `logo-256.png`, `logo-32.png`, `logo-16.png` | `logo.ico` |
| `logo_32x32.png`, `logo 16px.png`, `logo(48).png` | `logo.ico` |
| `logo.svg`, `logo-32.png`, `logo-16.png` | `logo.ico`: your PNGs at 32 and 16, the SVG for the rest |
| `16.png`, `32.png`, `256.png` in the folder `app` | `app.ico` |
| `cat.png`, `car.jpg`, `house.svg` | three icons |
| `logo.png`, `logo.svg`, `logo.jpg` | three icons, because there is no way to tell which one to use |
| two sets at once: `app-16`, `app-32`, `doc-16`, `doc-32` | `app.ico` and `doc.ico` |

**The number must be the real size of the image.** `photo2.png` stays `photo2`, and a `256.png` that is actually 300×300 becomes a separate icon.

#### Icon library

Select several `.ico` files, right-click and choose **Create icon library (.dll)**. The result opens in the *Change Icon* window of shortcuts and folders, with all the icons in one place.

- The library is named after the folder, and the icons follow the order of the file names (`2` before `10`).
- Icons are copied byte by byte, with all their sizes.
- The DLL holds only resources, no code.
- To add icons later, select them and choose **Add to icon library...**. Windows points to an icon by its position in the DLL, so the existing ones stay where they are, the new ones go to the end and repeated ones are skipped. Creating the library again instead sorts everything by name, which can change the icons of existing shortcuts.
- To replace an icon, select one `.ico`, choose **Replace in icon library...**, pick the DLL and type the number. Counting starts at 0. Only that position changes, so the shortcuts that use it get the new icon.
- The DLL does not store file names: adding an `.ico` with the same name does not replace anything.
- Only libraries created by ICONzinho can be changed. Other DLLs are never touched.
- If the DLL is in use, a copy of the old one may stay next to it with the `.old` extension, until the next time you add or replace icons.
- If any file is not a valid `.ico`, nothing is created and the message says which one.

#### Icons from programs and libraries

Right-click a program or library (`.exe`, `.dll`, also `.ocx`, `.cpl`, `.scr` and `.mun`) and choose **Extract icons (.ico)**. You can also drop it onto `ICONzinho.exe`.

- Icons are copied byte by byte, with all their sizes. Nothing is redrawn.
- A file with one icon gives `name.ico` next to it. With several, they go into a `name - icons` folder, numbered from 0 in the same order as the *Change Icon* window (`shell32 4.ico` is the fifth icon).
- If the folder is protected, like `C:\Windows\System32` or `Program Files`, the icons are saved on the Desktop.
- The original file is only read, never changed.

### Command line

The installer can enable the `iconz` command in the terminal (it adds the program folder to your user PATH; open a new terminal afterwards).

| Command | What it does |
|---|---|
| `iconz create FILES\|FOLDERS...` | Images to `.ico` |
| `iconz library FILES\|FOLDERS...` | `.ico` and `.icns` files to an icon library (`.dll`) |
| `iconz add LIBRARY.dll FILES\|FOLDERS...` | Adds `.ico` files to the end of a library |
| `iconz replace LIBRARY.dll NUMBER ICON.ico` | Replaces the icon in that position, counting from 0 |
| `iconz extract FILES\|FOLDERS...` | Icons of programs and libraries (`.exe`, `.dll`) to `.ico` |
| `iconz list FILE.dll\|FILE.exe` | Position and sizes of each icon, in any program or library |

| Option | Where | What it does |
|---|---|---|
| `-r`, `--recursive` | create, library, add, extract | Includes subfolders |
| `-o`, `--out PATH` | create, library, extract | Folder for the icons, or the `.dll` to write |
| `--ext png,svg` | create | Only these formats |
| `--per-folder` | library | One `.dll` in each folder |
| `--keep-margin` | all | Keeps the transparent margin of macOS icons (`.icns`) |
| `--index NUMBER` | extract | Only the icon in that position, counting from 0 |
| `--skip` | create, library, extract | Keeps files that already exist |
| `--overwrite` | create, library, extract | Replaces files that already exist |
| `-n`, `--dry-run` | create, library, add, replace, extract | Shows what would be done, without writing |
| `-q`, `--quiet` | create, library, add, replace, extract | Shows only errors |

```
iconz create "D:\Projects" -r -n          check first, without writing
iconz create "D:\Projects" -r --skip      one icon per set, in each folder
iconz create *.svg -o icons
iconz library icons -o my-icons.dll
iconz add my-icons.dll new\*.ico
iconz replace my-icons.dll 12 new.ico
iconz list C:\Windows\System32\shell32.dll
iconz extract C:\Windows\System32\shell32.dll --index 4 -o icons
```

Without `--skip` or `--overwrite`, an existing name becomes `name (2)`. Without `-o`, `extract` writes next to the file, so for protected folders give it `-o`. Exit code: 0 all good, 1 something failed, 2 wrong command.

### Formats in detail

| Format | Notes |
|---|---|
| PNG | Transparency supported |
| JPG/JPEG | Follows the EXIF rotation of phone photos |
| WebP | Transparency supported. Needs *WebP Image Extensions* (Microsoft Store) if Windows does not have it yet. Animated: first frame |
| SVG | CSS, text and filters supported. Needs Microsoft Edge or Google Chrome, and takes about 2 seconds. Scripts are not executed |
| BMP | 32-bit BMP keeps its transparency |
| GIF | Transparency supported. Animated: first frame |
| ICNS | Mac icons. macOS icons leave a transparent margin of about 10% on each side; it is trimmed so the drawing fills the icon, as on Windows (`--keep-margin` keeps it). Reads PNG and the older Mac formats (compressed RGB with mask, ARGB, 256 colors, black and white). Images in JPEG 2000, used by some older files, are skipped because Windows cannot read them. A `.icns` can also go straight into an icon library |

### How it scales

- **Photos and bitmaps:** Lanczos3, with premultiplied alpha. Among the filters tested, it came closest to the result of Photoshop.
- **SVG:** drawn at 1024×1024 by the browser engine, then reduced by exact pixel coverage. On flat artwork, Lanczos adds a light ring around edges and shifts colors.
- **Inside the `.ico`:** 256 is stored as PNG, the smaller sizes as 32-bit bitmaps, for compatibility.

### Build

Needs Windows 11, for the C# compiler (.NET Framework 4) and the Windows metadata that ship with it, and a `clang++` with MinGW for the new menu DLL: the one inside [Windhawk](https://windhawk.net) works, or [llvm-mingw](https://github.com/mstorsjo/llvm-mingw) in the PATH. The Windows SDK is not needed.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

This creates `ICONzinho.exe`, `iconz.exe` and `ICONzinho-Setup.exe` in the `dist` folder.

| File | Contents |
|---|---|
| `Program.cs` | Right-click program: entry point and Explorer queue |
| `ReplaceForm.cs` | Window that asks which icon to replace |
| `Cli.cs` | `iconz` command |
| `Converter.cs` | Grouping, `.ico` writing and library actions |
| `Uninstaller.cs` | Removal |
| `Loader.cs` | Reading of each format |
| `Icns.cs` | Reading of Mac icons (`.icns`) |
| `Resampler.cs` | Scaling |
| `IconLibrary.cs` | Icon library (`.dll`) reading and writing |
| `Common.cs` | Names, paths and language |
| `Setup.cs` | Installer |
| `UserPath.cs` | PATH entry |
| `MenuPackage.cs` | Installing and removing the new menu package |
| `menu/` | New menu: the DLL (`IExplorerCommand`), the MSIX manifest and the packaging tool |

In the classic menu, Explorer starts one process per selected file. Each one puts its path in a queue, and the first one waits for the others and converts everything together. In the new menu, the DLL receives all the files at once and hands them over.

### Limits

- Tested on Windows 11 x64. Other versions and ARM64 have not been tested.
- WebP files with EXIF rotation are not rotated.
- Embedded color profiles are ignored: export in sRGB.

### License

[MIT](LICENSE)

---

## Português

Selecione uma ou mais imagens, clique com o botão direito e escolha **Criar ícone (.ico)**. O ícone aparece ao lado das imagens. Não há janela para preencher, e nada fica rodando em segundo plano.

### O que faz

- Lê **PNG, JPG/JPEG, WebP, SVG, BMP, GIF e ícones do Mac (ICNS)**.
- Gera todos os tamanhos que o Windows pede: 16, 20, 24, 32, 40, 48, 64, 96, 128 e 256.
- Reduz com suavidade, sem serrilhado.
- Mantém a transparência.
- Junta vários `.ico` numa biblioteca de ícones (`.dll`).
- Extrai os ícones de programas e bibliotecas (`.exe`, `.dll`) em `.ico`.
- Nunca estica: imagem não quadrada é encaixada e centralizada num quadrado transparente.
- Nunca amplia: um ícone feito de uma imagem 100×100 não tem 128 nem 256.
- Nunca sobrescreve: se `logo.ico` já existe, cria `logo (2).ico`.

### Instalação

Abra o `ICONzinho-Setup.exe` e escolha inglês ou português. Instala só para o seu usuário, em `%LOCALAPPDATA%\Programs\ICONzinho`.

Você escolhe onde o item aparece:

| Opção | O que precisa |
|---|---|
| Só no menu clássico | Nada. No Windows 11 o item fica em *Mostrar mais opções*, ou Shift + clique direito |
| Só no menu novo do Windows 11 | Windows 11 de 64 bits e permissão de administrador uma vez, ao instalar |
| Nos dois menus | O mesmo do anterior |

O menu novo só aceita comandos de um pacote MSIX. O nosso **não tem assinatura digital**, e o Windows só instala um pacote assim com permissão de administrador. Nenhum certificado é adicionado ao seu computador. Se essa etapa for recusada, o menu clássico continua disponível. Para trocar os menus depois, abra o instalador de novo.

- **SmartScreen:** os arquivos não têm assinatura digital, então o Windows pode avisar. Escolha *Mais informações > Executar assim mesmo*.
- **Desinstalar:** *Configurações > Aplicativos > Aplicativos instalados*. Ou abra o `ICONzinho-Setup.exe` de novo: ele detecta a instalação e oferece reinstalar ou desinstalar. Os seus ícones são mantidos.
- **Instalação silenciosa:** `ICONzinho-Setup.exe /S /lang=pt` (ou `/lang=en`), com `/menu=classic`, `/menu=new` ou `/menu=both`; o padrão é o clássico. `/nopath` não mexe no PATH. Para remover: `/S /uninstall`.
- **Sem instalar:** arraste imagens para cima do `ICONzinho.exe`.

### Segredinhos e casos especiais

#### A sua arte em cada tamanho

Dê a cada arquivo o nome do seu tamanho, selecione todos e converta:

```
512.png  256.png  128.png  64.png  48.png  32.png  16.png   →  um ícone só, com o nome da pasta
```

- As suas imagens entram **sem alteração**, pixel por pixel. Útil quando você desenhou ou exportou cada tamanho à mão.
- Os tamanhos que faltarem são gerados a partir da maior imagem.
- Imagens acima de 256 servem só de base para isso, porque 256 é o maior tamanho de um `.ico`.
- Não precisa ter todos: `512.png` e `16.png` bastam.

#### Nomes que são agrupados

Arquivos da mesma pasta com o mesmo nome, fora o tamanho, viram um ícone só:

| Arquivos selecionados | Resultado |
|---|---|
| `logo-256.png`, `logo-32.png`, `logo-16.png` | `logo.ico` |
| `logo_32x32.png`, `logo 16px.png`, `logo(48).png` | `logo.ico` |
| `logo.svg`, `logo-32.png`, `logo-16.png` | `logo.ico`: os seus PNGs em 32 e 16, o SVG no resto |
| `16.png`, `32.png`, `256.png` na pasta `app` | `app.ico` |
| `gato.png`, `carro.jpg`, `casa.svg` | três ícones |
| `logo.png`, `logo.svg`, `logo.jpg` | três ícones, porque não há como saber qual usar |
| dois conjuntos de uma vez: `app-16`, `app-32`, `doc-16`, `doc-32` | `app.ico` e `doc.ico` |

**O número precisa ser o tamanho real da imagem.** `foto2.png` continua `foto2`, e um `256.png` que na verdade tem 300×300 vira um ícone à parte.

#### Biblioteca de ícones

Selecione vários `.ico`, clique com o botão direito e escolha **Criar biblioteca de ícones (.dll)**. O resultado abre na janela *Alterar Ícone* de atalhos e pastas, com todos os ícones num lugar só.

- A biblioteca leva o nome da pasta, e os ícones seguem a ordem dos nomes dos arquivos (`2` antes de `10`).
- Os ícones são copiados byte a byte, com todos os tamanhos.
- A DLL só tem recursos, sem código.
- Para acrescentar ícones depois, selecione-os e escolha **Adicionar à biblioteca de ícones...**. O Windows aponta para um ícone pela posição na DLL, então os que já estavam ficam onde estão, os novos vão para o fim e os repetidos são pulados. Já criar a biblioteca de novo põe tudo em ordem de nome, o que pode trocar os ícones dos atalhos existentes.
- Para substituir um ícone, selecione um `.ico`, escolha **Substituir na biblioteca de ícones...**, aponte a DLL e digite o número. A contagem começa em 0. Só aquela posição muda, então os atalhos que a usam passam a mostrar o ícone novo.
- A DLL não guarda nomes de arquivo: adicionar um `.ico` de mesmo nome não substitui nada.
- Só dá para alterar bibliotecas criadas pelo ICONzinho. Outras DLLs nunca são tocadas.
- Se a DLL estiver em uso, pode ficar ao lado uma cópia da antiga, com a extensão `.old`, até a próxima vez que você acrescentar ou substituir ícones.
- Se algum arquivo não for um `.ico` válido, nada é criado e a mensagem diz qual é.

#### Ícones de programas e bibliotecas

Clique com o botão direito num programa ou biblioteca (`.exe`, `.dll`, e também `.ocx`, `.cpl`, `.scr` e `.mun`) e escolha **Extrair ícones (.ico)**. Também dá para arrastar o arquivo para cima do `ICONzinho.exe`.

- Os ícones são copiados byte a byte, com todos os tamanhos. Nada é redesenhado.
- Um arquivo com um ícone só gera `nome.ico` ao lado dele. Com vários, eles vão para uma pasta `nome - ícones`, numerados a partir do 0 na mesma ordem da janela *Alterar Ícone* (`shell32 4.ico` é o quinto ícone).
- Se a pasta for protegida, como `C:\Windows\System32` ou `Arquivos de Programas`, os ícones são salvos na Área de Trabalho.
- O arquivo original só é lido, nunca alterado.

### Linha de comando

O instalador pode ativar o comando `iconz` no terminal (ele põe a pasta do programa no PATH do seu usuário; abra um terminal novo depois).

| Comando | O que faz |
|---|---|
| `iconz create ARQUIVOS\|PASTAS...` | Imagens para `.ico` |
| `iconz library ARQUIVOS\|PASTAS...` | `.ico` e `.icns` para uma biblioteca de ícones (`.dll`) |
| `iconz add BIBLIOTECA.dll ARQUIVOS\|PASTAS...` | Adiciona `.ico` ao fim de uma biblioteca |
| `iconz replace BIBLIOTECA.dll NÚMERO ÍCONE.ico` | Troca o ícone daquela posição, contando do 0 |
| `iconz extract ARQUIVOS\|PASTAS...` | Ícones de programas e bibliotecas (`.exe`, `.dll`) para `.ico` |
| `iconz list ARQUIVO.dll\|ARQUIVO.exe` | Posição e tamanhos de cada ícone, em qualquer programa ou biblioteca |

| Opção | Onde | O que faz |
|---|---|---|
| `-r`, `--recursive` | create, library, add, extract | Inclui as subpastas |
| `-o`, `--out CAMINHO` | create, library, extract | Pasta dos ícones, ou a `.dll` a gravar |
| `--ext png,svg` | create | Só estes formatos |
| `--per-folder` | library | Uma `.dll` em cada pasta |
| `--keep-margin` | todos | Mantém a margem transparente dos ícones do macOS (`.icns`) |
| `--index NÚMERO` | extract | Só o ícone daquela posição, contando do 0 |
| `--skip` | create, library, extract | Mantém os arquivos que já existem |
| `--overwrite` | create, library, extract | Substitui os arquivos que já existem |
| `-n`, `--dry-run` | create, library, add, replace, extract | Mostra o que seria feito, sem gravar |
| `-q`, `--quiet` | create, library, add, replace, extract | Mostra só os erros |

```
iconz create "D:\Projetos" -r -n          confere antes, sem gravar
iconz create "D:\Projetos" -r --skip      um ícone por conjunto, em cada pasta
iconz create *.svg -o icones
iconz library icones -o meus-icones.dll
iconz add meus-icones.dll novos\*.ico
iconz replace meus-icones.dll 12 novo.ico
iconz list C:\Windows\System32\shell32.dll
iconz extract C:\Windows\System32\shell32.dll --index 4 -o icones
```

Sem `--skip` nem `--overwrite`, um nome que já existe vira `nome (2)`. Sem `-o`, o `extract` grava ao lado do arquivo, então para pastas protegidas use `-o`. Código de saída: 0 tudo certo, 1 algo falhou, 2 comando errado.

### Formatos em detalhe

| Formato | Observações |
|---|---|
| PNG | Aceita transparência |
| JPG/JPEG | Respeita a rotação EXIF das fotos de celular |
| WebP | Aceita transparência. Precisa das *Extensões de Imagem do WebP* (Microsoft Store), se o Windows ainda não as tiver. Animado: primeiro quadro |
| SVG | Aceita CSS, texto e filtros. Precisa do Microsoft Edge ou do Google Chrome e leva cerca de 2 segundos. Scripts não são executados |
| BMP | O BMP de 32 bits mantém a transparência |
| GIF | Aceita transparência. Animado: primeiro quadro |
| ICNS | Ícones do Mac. Os ícones do macOS deixam uma margem transparente de uns 10% de cada lado; ela é recortada para o desenho ocupar o ícone, como no Windows (`--keep-margin` mantém). Lê PNG e os formatos antigos do Mac (RGB compactado com máscara, ARGB, 256 cores, preto e branco). Imagens em JPEG 2000, usadas por alguns arquivos antigos, são puladas porque o Windows não as lê. Um `.icns` também pode entrar direto numa biblioteca de ícones |

### Como reduz

- **Fotos e bitmaps:** Lanczos3, com alfa premultiplicado. Entre os filtros testados, foi o que mais se aproximou do Photoshop.
- **SVG:** desenhado em 1024×1024 pelo motor do navegador e reduzido por cobertura exata de pixel. Em desenho de cor chapada, o Lanczos cria um anel claro nas bordas e altera as cores.
- **Dentro do `.ico`:** o 256 é guardado como PNG e os menores como bitmap de 32 bits, por compatibilidade.

### Compilar

Precisa do Windows 11, pelo compilador de C# (.NET Framework 4) e pelos metadados que vêm com ele, e de um `clang++` com MinGW para a DLL do menu novo: serve o que vem com o [Windhawk](https://windhawk.net), ou o [llvm-mingw](https://github.com/mstorsjo/llvm-mingw) no PATH. Não precisa do SDK do Windows.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Gera `ICONzinho.exe`, `iconz.exe` e `ICONzinho-Setup.exe` na pasta `dist`.

| Arquivo | Conteúdo |
|---|---|
| `Program.cs` | Programa do clique direito: entrada e fila do Explorer |
| `ReplaceForm.cs` | Janela que pergunta qual ícone substituir |
| `Cli.cs` | Comando `iconz` |
| `Converter.cs` | Agrupamento, gravação do `.ico` e ações da biblioteca |
| `Uninstaller.cs` | Remoção |
| `Loader.cs` | Leitura de cada formato |
| `Icns.cs` | Leitura de ícones do Mac (`.icns`) |
| `Resampler.cs` | Redimensionamento |
| `IconLibrary.cs` | Leitura e gravação da biblioteca (`.dll`) |
| `Common.cs` | Nomes, caminhos e idioma |
| `Setup.cs` | Instalador |
| `UserPath.cs` | Entrada no PATH |
| `MenuPackage.cs` | Instalação e remoção do pacote do menu novo |
| `menu/` | Menu novo: a DLL (`IExplorerCommand`), o manifesto MSIX e a ferramenta que empacota |

No menu clássico, o Explorer abre um processo por arquivo selecionado. Cada um põe o seu caminho numa fila, e o primeiro espera os outros e converte tudo junto. No menu novo, a DLL recebe todos os arquivos de uma vez e os repassa.

### Limites

- Testado no Windows 11 x64. Outras versões e ARM64 não foram testadas.
- WebP com rotação EXIF não é girado.
- Perfis de cor embutidos são ignorados: exporte em sRGB.

### Licença

[MIT](LICENSE)
