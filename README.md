# DSA221 · Замын хөдөлгөөний симуляц

Дөрвөн чиглэлтэй уулзварын автомашины урсгал, дараалал, гэрлэн дохиог нэг секундтэй тэнцэх алхмаар загварчлах өгөгдлийн бүтцийн төсөл.

## 1. Ерөнхий мэдээлэл

| Талбар | Утга |
| --- | --- |
| Оюутны нэр | Нандин-Эрдэнэ.Л |
| Оюутны код | B24FA1357 |
| Хувилбар | **B**: Queue, Graph, Stack. Queue-г linked list-ээр хэрэгжүүлсэн. Заавал хийх нэмэлт №7. |
| Хэл | C# (.NET 10) |
| Програмын төрөл | Консол програм болон Blazor WebAssembly вэб хувилбар. Хоёулаа ижил C# симуляц, өгөгдлийн бүтцийг ашиглана. |

## 2. Ажиллуулах заавар

### Шаардлагатай орчин

- .NET 10 SDK (`dotnet --version` нь 10.x гэж гарна)
- Бүх командыг репогийн үндсэн хавтаснаас ажиллуулна.

### Build хийх

```powershell
dotnet build TrafficSimulation/TrafficSimulation.csproj
```

### Консол хувилбар

```powershell
dotnet run --project TrafficSimulation/TrafficSimulation.csproj
```

| Консолын команд | Үйлдэл |
| --- | --- |
| `setup 42 5 2 1 0.3 0.3 0.3 0.3` | Seed 42, ногоон 5, шар 2, бүх чиглэл улаан 1 секунд, N/E/S/W тус бүрийн ирэх магадлал 0.3. Симуляцын цаг, тоолуурыг шинээр эхлүүлнэ. |
| `add N left` | Хойд чиглэлийн зүүн эргэх эгнээнд гараар машин нэмнэ. `straight`, `right`, `left` утгуудыг ашиглана. |
| `accident N 3 4` | Хойд чиглэлийн 3–6-р алхамд хаалт товлоно. |
| `undo` | Хараахан эхлээгүй хамгийн сүүлд товлосон ослыг буцаана. |
| `step`, `run 100`, `start 20` | Нэг алхам, багцаар эсвэл дэлгэц дээр удаашруулж ажиллуулна. `start` горимд `P` дарж түр зогсооно. Дахин `start` өгвөл зогссон алхмаасаа үргэлжилнэ. |
| `status`, `find 1` | Гэрэл, эгнээ, статистикийг харна эсвэл дараалалд байгаа машин дугаараар хайна. |
| `reset` | Ижил тохиргоо, seed, ослын хуваариар 0-р алхмаас шинээр эхэлнэ. Гараар нэмсэн машинууд арилна. |
| `compare 100 3 5 8` | Ижил нөхцөлд 100 алхам ажиллуулж, 3, 5, 8 секундын ногоон хугацааг харьцуулна. |
| `help`, `quit` | Командын тусламж харна эсвэл програмаас гарна. |

### Жишээ seed

```text
setup 42 5 2 1 0.3 0.3 0.3 0.3
run 100
```

Хэдэн удаа ажиллуулсан ч доорх үр дүн яг ижил гарна:

```text
Step 100 | Seed 42 | Phase seconds 2
Approach  Light   Road      Straight  Right  Left  Waiting  Passed  Avg wait (s)
North     Green   Open            0      0     0        0      34         16.03
East      Red     Open            1      2     1        4      23         13.22
South     Red     Open            1      1     1        3      18         11.50
West      Red     Open            2      0     1        3      36         18.44
```

### Хамгаалалтын үзүүлэн

```powershell
dotnet run --project TrafficSimulation/TrafficSimulation.csproj -- --demo 42
dotnet run --project TrafficSimulation/TrafficSimulation.csproj -- --queue-demo
```

Эхний команд 4-р алхамд хойд чиглэлийн хаалт, 7-р алхамд дахин нээгдсэн байдлыг харуулна. 100 алхмын дараа чиглэл бүрийн статистик болон ногоон хугацааны харьцуулалт гарна. Багш өөр seed өгвөл `42`-ыг солино. Хоёр дахь команд хоосон дараалал, FIFO дараалал, хоосорсны дараа дахин машин нэмэхийг тусад нь үзүүлнэ.

### Вэб хувилбар

Браузерын хувилбар нь консолын төслийн C# симуляц, өгөгдлийн бүтцийг Blazor WebAssembly дээр ашигладаг. `Жишээ ачаалах` товчоор seed 42, гурван эгнээний машин болон 3–6-р алхмын хойд чиглэлийн ослыг оруулна. Симуляцыг нэг алхмаар эсвэл автоматаар ажиллуулж болно.

```powershell
dotnet run --project TrafficSimulation.Web/TrafficSimulation.Web.csproj
```

Уулзварыг дээрээс харсан зургаар (`TrafficSimulation.Web/Components/IntersectionView.razor`) харуулна. Чиглэл бүрийн шулуун, баруун, зүүн эгнээнд дараалалд байгаа машин бүр зурагдана. Нэг эгнээнд 5-аас олон машин байвал үлдсэнийг `+N` гэж бичнэ. Гэрлэн дохио симуляцын төлвөөр асч, ослоор хаагдсан чиглэлд хаалт гарна. Зураг нь зөвхөн `Simulation.GetStatus`-ийн тоог уншина. Симуляц, өгөгдлийн бүтцийн кодыг өөрчлөхгүй.

Барилга, хаалтын зургууд (`TrafficSimulation.Web/wwwroot/img/kitbitz/`) Figma Community дээрх Kitbitz City чимэглэлийн багцаас авсан, CC0 лицензтэй. Зам, гэрлэн дохио, машиныг тэр багцын өнгө, хэв маягаар SVG-ээр зурсан.

Vercel-д `vercel.json` нь `scripts/build-web.sh`-г ажиллуулж, `dotnet publish`-ийн `wwwroot` файлуудыг байршуулна.

## 3. Өгөгдлийн бүтцүүд

Бүтэц бүрийг энгийн массив, класс ашиглан хэрэгжүүлсэн. `List<T>`, `Queue<T>`, `Stack<T>`, `Dictionary`, `HashSet`, `LinkedList<T>`, LINQ эрэмбэлэлт ашиглаагүй.

| Бүтэц | Файл | Хаана ашигласан | Яагаад сонгосон | Хэрэгжүүлсэн үйлдлүүд |
| --- | --- | --- | --- | --- |
| Queue, linked list (`CarQueue`) | `TrafficSimulation/CarQueue.cs` | Орох чиглэл бүрт шулуун, баруун, зүүн гурван эгнээ байгаа тул нийт 4 × 3 = 12 дараалал. | Эгнээнд түрүүлж ирсэн машин түрүүлж нэвтэрнэ (FIFO). Толгой, сүүлээ хадгалснаар нэмэх, гаргах хоёулаа O(1). | `Enqueue`, `TryDequeue`, `TryPeek`, `ContainsId` (хайх), `Count` |
| Graph, adjacency matrix (`MovementGraph`) | `TrafficSimulation/MovementGraph.cs` | Орох 4, гарах 4 замыг орой, шулуун болон эргэх хөдөлгөөнийг ирмэг болгосон. Осол гарсан чиглэлийг хааж, гэрлэн дохио нээлттэй чиглэлийг сонгоно. | 8 оройтой жижиг граф тул 8 × 8 матрицаар ирмэгийг O(1)-д шалгана. | `SetMovement` (ирмэг нэмэх, устгах), `CanMove` (ирмэг хайх), `SetClosed`, `IsClosed`, `HasOpenMovement`, `ExitFor` |
| Stack, linked list (`AccidentStack`) | `TrafficSimulation/AccidentStack.cs` | Товлосон ослуудын хуваарь. | Хэрэглэгч хамгийн сүүлд оруулсан, эхлээгүй ослыг `undo`-гоор буцаана. Энэ нь LIFO зарчим. | `Push`, `TryPop`, `TryPeek`, `Snapshot`, `Count` |
| Hash Table, separate chaining (`ResultHashTable`, нэмэлт бүтэц) | `TrafficSimulation/TimingOptimizer.cs` | №5 хугацааны оновчлолд туршсан ногоон хугацаа бүрийн үр дүн. | Ижил ногоон хугацааг дахин тооцохоос өмнө үр дүнг түлхүүрээр нь дунджаар O(1)-д хайна. | `Set` (нэмэх, давхардсан түлхүүрийг шинэчлэх), `TryGet` (хайх) |

### Машины загвар

Машин дугаар, ирсэн алхмаа хадгална. Орох чиглэл болон эргэлтийг машины орсон эгнээ тодорхойлно. Нэвтэрсэн алхмаас ирсэн алхмыг хасаж хүлээлгийн хугацааг тооцно.

### Үндсэн алгоритм: нэг алхам = 1 секунд

1. Чиглэл бүрийн ирэх магадлалаар шинэ машин нэмэх эсэхийг шийднэ. Гараар нэмсэн машиныг мөн тухайн чиглэлийн дараалалд оруулна.
2. Товлосон ослын хаалтыг шинэчилнэ. Гэрлэн дохионы хугацааг нэгээр багасгаж, хугацаа дуусвал төлөвийг солино. Ногоон чиглэл хаагдвал шар, дараа нь бүх улаан төлвөөр дамжин дараагийн нээлттэй чиглэлийг сонгоно.
3. Ногоон гэрэлтэй чиглэлийн зөвшөөрөгдсөн эгнээ тус бүрээс нэг машин хүртэл нэвтрүүлнэ.
4. Чиглэл тус бүрийн нэвтэрсэн болон хүлээж буй машины тоо, хүлээлгийн хугацааг шинэчилнэ.

Ижил тохиргоо, seed болон гараар оруулсан ижил үйлдлүүдээр симуляцыг давтахад үр дүн ижил байна.

### Класс диаграм

```mermaid
classDiagram
    Simulation *-- CarQueue : 12 эгнээ
    CarQueue o-- Car
    Simulation *-- MovementGraph
    Simulation ..> AccidentStack : ослын хуваарь авна
    AccidentStack o-- Accident
    TimingOptimizer ..> Simulation : ижил нөхцөлөөр туршина
    TimingOptimizer *-- ResultHashTable
```

## 4. Big-O хүснэгт

| Бүтэц | Үйлдэл | Хугацаа |
| --- | --- | --- |
| `CarQueue` | `Enqueue`, `TryDequeue`, `TryPeek`, `Count` | O(1) |
| `CarQueue` | `ContainsId` | O(n), n нь эгнээний машины тоо |
| `MovementGraph` | `SetMovement`, `CanMove`, `SetClosed`, `IsClosed`, `ExitFor` | O(1) |
| `MovementGraph` | `HasOpenMovement` | O(1), гурван эргэлт хүртэл шалгана |
| `AccidentStack` | `Push`, `TryPop`, `TryPeek`, `Count` | O(1) |
| `AccidentStack` | `Snapshot` | O(a), a нь товлосон ослын тоо |
| `ResultHashTable` | `Set`, `TryGet` | O(1 + k), k нь тухайн сагсны гинжний урт. Хамгийн муу тохиолдолд O(m), m нь хадгалсан тохиргооны тоо. |
| `Simulation` | Нэг алхам (`Step`) | O(1 + a), дөрвөн чиглэл, 12 эгнээ тогтмол |
| `Simulation` | `ContainsCar` (`find`) | O(N), N нь бүх эгнээнд хүлээж буй машины тоо |

Үр ашгийн үндэслэл:

- Queue-г энгийн массиваар хийгээд эхний элементийг устгавал бусад элементийг шилжүүлэх тул O(n) болно. `head`, `tail` заагчтай linked list-д нэмэх, гаргах хоёулаа O(1).
- Граф ердөө 8 оройтой тул adjacency matrix 64 нүдтэй. Ирмэг байгаа эсэхийг жагсаалтаар хайхгүй, шууд индексээр O(1)-д шалгана.
- Hash table-гүй бол туршсан үр дүнгээ жагсаалтаас хайхад O(m) болно. Hash table-д дунджаар O(1).

## 5. Нэмэлт хөгжүүлэлт

| № | Нэмэлт | Түвшин / оноо | Голлох бүтэц | Ажиллагааны товч тайлбар |
| --- | --- | --- | --- | --- |
| 7 | Ослын нөхцөл (B хувилбарын заавал хийх нэмэлт) | ★★★ / 12 | Graph, Stack | Сонгосон чиглэлийг өгсөн алхмаас эхлэн тодорхой хугацаанд хаана. Тэнд хүлээж буй машинууд дараалалдаа үлдэнэ. Бусад чиглэл үргэлжлэн ажиллаж, хугацаа дуусахад хаасан чиглэл дахин нээгдэнэ. |
| 5 | Хугацааны оновчлол | ★★★ / 12 | Hash Table | Ижил seed, санамсаргүй ирэлт, алхмын тоо болон ослын хуваариар өөр өөр ногоон хугацааг туршина. Алхам бүрийн төгсгөлд хүлээж буй машины тоог нийлүүлж нийт хүлээлгийг олно. Нийт хүлээлгийг ирсэн машины тоонд хуваахад туршилтын төгсгөлд эгнээнд үлдсэн машинуудын хүлээлт мөн тооцогдоно. Дундаж нь хамгийн бага гарсан хугацааг санал болгоно. Seed 42, 100 алхмын жишээнд 3, 5, 8 секундын дундаж нь 15.81, 15.17, 17.13 секунд гарсан. |
| 8 | Эгнээ, чиглэл сонгох | ★★ / 8 | Queue (олон) | Орох чиглэл бүрт шулуун, баруун, зүүн эргэх тусдаа эгнээ байна. Машин зорчих эгнээндээ дараалалд орно. Чиглэл ослоор хаагдвал гурван эгнээнээс нь машин нэвтрүүлэхгүй. |

## 6. Тест

```powershell
dotnet run --project TrafficSimulation.Tests/TrafficSimulation.Tests.csproj
```

| Хэсэг | Амжилттай шалгалт | Шалгасан жишээ |
| --- | --- | --- |
| Queue | 6 | Хоосон, FIFO, `TryPeek`, дахин дүүргэх, байхгүй ID, тусдаа эгнээ |
| Graph | 6 | Гурван эргэлт, ирмэг устгах, хаах, дахин нээх |
| Stack | 6 | Хоосон, LIFO, `TryPeek`, хуваарийн хуулбар |
| Hash Table | 5 | Хоосон, давхардсан түлхүүр, мөргөлдөөн, байхгүй түлхүүр |
| Симуляц | 15 | Гэрлийн төлөв, ослын давхцал, хаалттай эгнээ, дахин нээлт, 0 ба 1 магадлал, seed-ийн давталт |
| Оновчлол | 3 | Ижил ирэлтийн тоо, үр дүн дахин ашиглах, хуримтлагдсан хүлээлт |

### Хязгаарын тохиолдлууд

| Удирдамжийн хязгаарын тохиолдол | Шалгасан тест |
| --- | --- |
| Хоосон бүтцээс устгах | `queue: empty dequeue`, `stack: empty pop` |
| Дүүрсэн массив | Queue, Stack нь linked list тул тогтмол багтаамжгүй, дүүрэхгүй. Hash table нь мөргөлдөөнийг гинжээр шийддэг тул сагс дүүрдэггүй: `hash table: colliding keys` |
| Давхардсан түлхүүр | `hash table: duplicate key updates value` |
| Байхгүй элемент хайх | `queue: search present and absent ID after refill`, `hash table: empty search`, `hash table: missing key in a populated bucket` |

### Үр дүн

2026-12-07-нд ажиллуулахад 41 тест бүгд амжилттай гарсан.

<details>
<summary>Тестийн бүтэн гаралт</summary>

```text
PASS queue: empty dequeue
PASS queue: empty peek
PASS queue: repeated peek preserves order and size
PASS queue: FIFO order
PASS queue: search present and absent ID after refill
PASS queue: refill after draining and lane independence
PASS graph: straight, right, and left exits
PASS graph: remove one edge
PASS graph: close approach
PASS graph: closure leaves other approaches open
PASS graph: reopening preserves edge restrictions
PASS graph: restore edge
PASS stack: empty pop
PASS stack: empty peek and snapshot
PASS stack: peek preserves contents
PASS stack: snapshot is oldest first
PASS stack: LIFO order
PASS stack: snapshot survives later edits
PASS hash table: empty search
PASS hash table: insert and retrieve
PASS hash table: colliding keys
PASS hash table: duplicate key updates value
PASS hash table: missing key in a populated bucket
PASS simulation: green direction starts and red queue waits
PASS simulation: yellow transition
PASS simulation: all-red interval
PASS simulation: car passes with measured wait
PASS simulation: accident blocks three lanes and skips the closed approach
PASS simulation: overlapping accidents retain the closure
PASS simulation: closure expires exactly on schedule
PASS simulation: reopened lanes serve queued cars
PASS simulation: all closed stays red
PASS simulation: all-closed recovery
PASS simulation: arrival probability boundaries
PASS simulation: same seed repeats North results
PASS simulation: same seed repeats East results
PASS simulation: same seed repeats South results
PASS simulation: same seed repeats West results
PASS optimizer: repeated key returns the same result
PASS optimizer: candidates experience the same arrivals
PASS optimizer: valid wait totals
```

</details>

## 7. AI ашигласан тэмдэглэл

| Хэрэгсэл | Зорилго |
| --- | --- |
| Codex | Репо тохируулах, дизайн, өгөгдлийн бүтэц, үндсэн симуляц, консолын үзүүлэн, тест болон README бэлтгэх |
| Claude Code | Төслийг удирдамжтай тулгаж дутуу зүйлийг шалгах, README-г Хавсралт 1-ийн загвараар засах, вэб хувилбарын уулзварын зургийг Kitbitz City загвараар шинэчлэх |

Энэ репо дахь хэрэгжүүлэлтийг Codex бичсэн. Вэб хувилбарын уулзварын зураг (`TrafficSimulation.Web/Components/IntersectionView.razor`)-ийг Claude Code бичсэн. Удирдамжийн 6-р хэсэгт өгөгдлийн бүтэц болон үндсэн симуляцын кодыг оюутан өөрөө бичихээр заасан.

Хэрэглэгчийн бичсэн жишээ prompt-ууд:

- Codex: `ok enqueue tryDecuecue nem`
- Codex: `yuve eniig tged yaj simulatorguigeer harhiin bagsh`
- Codex: `12.5 nii udur duusahaar tuluvlu tusluu 12.6nd hamgaalahaar bolson`
- Claude Code: `tusliin udirdamjiig unshaad tged dutuu bolon nemeh um bnu guyu uz`
- Claude Code: `<Figma холбоос> eniig haraad iim zagvartai hivel goy um bishuu`

## 8. Мэдэгдэж буй хязгаарлалт

- Уулзвар нэг удаад нэг орох чиглэлд ногоон асаана. Тухайн чиглэлийн эгнээ тус бүр алхамд нэг машин нэвтрүүлэх чадвартай гэж загварчилсан.
- Хугацааны харьцуулалт гараар нэмсэн машиныг оролцуулахгүй. Санамсаргүй ирэлт болон товлосон ослууд бүх туршилтад ижил байна.
- `reset` нь гараар нэмсэн машинуудыг дахин оруулахгүй. Зөвхөн тохиргоо, seed, ослын хуваарь хадгалагдана.
- Машин ирэхэд эгнээг санамсаргүйгээр сонгодог (`random.Next(3)`). Иймээс ижил seed өгсөн ч удирдамжийн жишээ кодоос өөр тоо гарна. Гэхдээ энэ програмыг ижил seed-ээр давтан ажиллуулахад үр дүн ижил байна.
- `ResultHashTable` нь 17 сагстай, хэмжээгээ томруулдаггүй, устгах үйлдэлгүй. `compare` команд бүр шинэ хүснэгт үүсгэдэг тул өмнөх харьцуулалтын үр дүн хадгалагдахгүй.
