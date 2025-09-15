using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ParidadeMaui.Resources.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Item> _fullItems;
        private ObservableCollection<Item> _filteredItems;

        public ObservableCollection<Item> FilteredItems
        {
            get => _filteredItems;
            set
            {
                _filteredItems = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            _fullItems =
        [
                new Item {
                    NomeItem = "Arara",
                    ImagemItem = "img_arara.png",
                    NomeCientifico = "Ara",
                    Descricao = "A arara é uma ave colorida, conhecida por suas penas vibrantes e bico forte.",
                    Peso = "1,5 kg",
                    Tamanho = "80-90 cm",
                    Habitat = "Florestas tropicais da América",
                    Dieta = "Herbívora (frutas, sementes e nozes)"
                },
                new Item {
                    NomeItem = "Baleia",
                    ImagemItem = "img_baleia.png",
                    NomeCientifico = "Cetacea",
                    Descricao = "A baleia é o maior mamífero marinho, famosa por seu canto e por migrações de longa distância.",
                    Peso = "até 180.000 kg",
                    Tamanho = "até 30 m",
                    Habitat = "Oceanos, em todo o mundo",
                    Dieta = "Carnívora (krill, plâncton e peixes pequenos)"
                 },

                new Item 
                { 
                    NomeItem = "Cachorro", 
                    ImagemItem = "img_cachorro.png", 
                    NomeCientifico = "Canis lupus familiaris", 
                    Descricao = "O melhor amigo do homem, Um mamífero onívoro que evoluiu junto da humanidade.",
                    Peso = "Depende da raça, mas vai de 1,4 kg até 110 kg",
                    Tamanho = "Depende da raça mas vai de 15cm até 110 cm",
                    Habitat = "Em qualquer local onde um humano vive",
                    Dieta = "Onívoro"
                },

                new Item {
                    NomeItem = "Cavalo",
                    ImagemItem = "img_cavalo.png",
                    NomeCientifico = "Equus ferus caballus",
                    Descricao = "O cavalo é um mamífero domesticado, utilizado pelo homem para transporte, trabalho e esportes.",
                    Peso = "380-1.000 kg",
                    Tamanho = "1,4-1,8 m de altura",
                    Habitat = "Pastagens e áreas abertas",
                    Dieta = "Herbívoro (grama e feno)"
                },
                new Item {
                    NomeItem = "Coelho",
                    ImagemItem = "img_coelho.png",
                    NomeCientifico = "Oryctolagus cuniculus",
                    Descricao = "O coelho é um mamífero pequeno, conhecido por suas orelhas compridas e reprodução rápida.",
                    Peso = "1-2 kg",
                    Tamanho = "30-50 cm",
                    Habitat = "Campos, florestas e pradarias",
                    Dieta = "Herbívoro (vegetais, folhas e raízes)"
                },
                new Item {
                    NomeItem = "Coruja",
                    ImagemItem = "img_coruja.png",
                    NomeCientifico = "Strigiformes",
                    Descricao = "A coruja é uma ave de rapina noturna, famosa por sua visão aguçada e pescoço capaz de girar 270º.",
                    Peso = "0,1-4 kg",
                    Tamanho = "15-70 cm",
                    Habitat = "Florestas, campos e áreas urbanas",
                    Dieta = "Carnívora (roedores, insetos e peixes)"
                },
                new Item {
                    NomeItem = "Elefante",
                    ImagemItem = "img_elefante.png",
                    NomeCientifico = "Elephantidae",
                    Descricao = "O elefante é o maior mamífero terrestre existente, famoso por sua tromba e orelhas grandes.",
                    Peso = "3.000-6.000 kg",
                    Tamanho = "3-4 m de altura",
                    Habitat = "Florestas e savanas",
                    Dieta = "Herbívoro (ervas, folhas e galhos)"
                },

                new Item 
                { 
                    NomeItem = "Gato", 
                    ImagemItem = "img_gato.png",
                    NomeCientifico = "Felis catus",
                    Descricao = "O gato é um pequeno mamífero carnvoro que vive com a humanidade, sendo considerado por muitos um dos mais fofos",
                    Peso = "de 4 a 9 kg",
                    Tamanho = "de 45 cm",
                    Habitat = "Em qualquer local onde um humano vive",
                    Dieta = "Carnívoro"
                },
                new Item {
                   NomeItem = "Girafa",
                   ImagemItem = "img_girafa.png",
                   NomeCientifico = "Giraffa camelopardalis",
                   Descricao = "A girafa é o mamífero terrestre mais alto, conhecida por seu pescoço extremamente longo e manchas.",
                   Peso = "800-1.900 kg",
                   Tamanho = "4-5 m de altura",
                   Habitat = "Savanas da África",
                   Dieta = "Herbívora (folhas e brotos de árvores)"
                },
                new Item {
                    NomeItem = "Guaxinim",
                    ImagemItem = "img_guaxinim.png",
                    NomeCientifico = "Procyon lotor",
                    Descricao = "O guaxinim é um mamífero conhecido por sua face \"mascarada\" e cauda anelada, com grande habilidade manual.",
                    Peso = "2-10 kg",
                    Tamanho = "40-70 cm",
                    Habitat = "Florestas, pântanos e áreas urbanas",
                    Dieta = "Onívoro (insetos, frutas e lixo)"
                },
                new Item {
                    NomeItem = "Leão",
                    ImagemItem = "img_leao.png",
                    NomeCientifico = "Panthera leo",
                    Descricao = "O leão é um mamífero carnívoro, conhecido como o 'rei da selva', vivendo em grupos sociais.",
                    Peso = "150-250 kg",
                    Tamanho = "1,2 m de altura",
                    Habitat = "Savanas e pastagens",
                    Dieta = "Carnívoro (mamíferos de médio e grande porte)"
                },
                new Item {
                    NomeItem = "Macaco",
                    ImagemItem = "img_macaco.png",
                    NomeCientifico = "Haplorhini",
                    Descricao = "O macaco é um primata conhecido por sua inteligência, agilidade e comportamento social complexo.",
                    Peso = "1-45 kg",
                    Tamanho = "40-90 cm",
                    Habitat = "Florestas e selvas",
                    Dieta = "Onívoro (frutas, sementes, insetos)"
                },
                new Item {
                    NomeItem = "Pinguim",
                    ImagemItem = "img_pinguim.png",
                    NomeCientifico = "Spheniscidae",
                    Descricao = "O pinguim é uma ave marinha que não voa, adaptada para viver em ambientes aquáticos frios.",
                    Peso = "1-40 kg",
                    Tamanho = "30-120 cm",
                    Habitat = "Antártida e ilhas subantárticas",
                    Dieta = "Carnívoro (peixes e crustáceos)"
                },
                new Item {
                    NomeItem = "Raposa",
                    ImagemItem = "img_raposa.png",
                    NomeCientifico = "Vulpes vulpes",
                    Descricao = "A raposa é um mamífero onívoro e solitário, conhecida por sua astúcia e pelagem densa.",
                    Peso = "3-14 kg",
                    Tamanho = "40-90 cm",
                    Habitat = "Diversos, de florestas a desertos",
                    Dieta = "Onívora (roedores, frutas e insetos)"
                },
                new Item {
                    NomeItem = "Sapo",
                    ImagemItem = "img_sapo.png",
                    NomeCientifico = "Anura",
                    Descricao = "O sapo é um anfíbio que se alimenta de insetos, conhecido por sua pele úmida e saltos poderosos.",
                    Peso = "100-500 g",
                    Tamanho = "5-25 cm",
                    Habitat = "Locais úmidos, como florestas e pântanos",
                    Dieta = "Carnívoro (insetos e vermes)"
                },
                new Item {
                    NomeItem = "Tigre",
                    ImagemItem = "img_tigre.png",
                    NomeCientifico = "Panthera tigris",
                    Descricao = "O tigre é o maior felino do mundo, reconhecido por suas listras verticais e força imensa.",
                    Peso = "100-300 kg",
                    Tamanho = "2,5-3,3 m",
                    Habitat = "Florestas e savanas da Ásia",
                    Dieta = "Carnívoro (veados, javalis e búfalos)"
                },
                new Item {
                    NomeItem = "Tubarão",
                    ImagemItem = "img_tubarao.png",
                    NomeCientifico = "Selachimorpha",
                    Descricao = "O tubarão é um peixe cartilaginoso, predador dos oceanos, com um olfato e audição aguçados.",
                    Peso = "30-2.000 kg",
                    Tamanho = "1-6 m",
                    Habitat = "Oceanos, em diferentes profundidades",
                    Dieta = "Carnívoro (peixes, focas e tartarugas)"
                },
                new Item {
                    NomeItem = "Urso",
                    ImagemItem = "img_urso.png",
                    NomeCientifico = "Ursidae",
                    Descricao = "O urso é um mamífero robusto, onívoro, conhecido por sua força, hibernação e andar pesado.",
                    Peso = "80-600 kg",
                    Tamanho = "1,5-2 m",
                    Habitat = "Florestas, montanhas e ártico",
                    Dieta = "Onívoro (peixes, frutas e mel)"
                },
                new Item {
                    NomeItem = "Vaca",
                    ImagemItem = "img_vaca.png",
                    NomeCientifico = "Bos taurus",
                    Descricao = "A vaca é um mamífero domesticado, herbívoro, criado principalmente para produção de leite e carne.",
                    Peso = "500-1.000 kg",
                    Tamanho = "1,2-1,5 m de altura",
                    Habitat = "Pastos e fazendas",
                    Dieta = "Herbívora (grama e feno)"
                },
                new Item {
                    NomeItem = "Zebra",
                    ImagemItem = "img_zebra.png",
                    NomeCientifico = "Equus zebra",
                    Descricao = "A zebra é um equino africano, famosa por seu padrão de listras pretas e brancas.",
                    Peso = "200-450 kg",
                    Tamanho = "1,2-1,5 m de altura",
                    Habitat = "Savanas e pastagens da África",
                    Dieta = "Herbívora (gramíneas)"
                }
        ];
            _filteredItems = new ObservableCollection<Item>(_fullItems);
            FilteredItems = [.. _fullItems];
        }

        public void PerformSearch(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                FilteredItems = [.. _fullItems];
                return;
            }

            var filteredList = _fullItems
                .Where(item => item.NomeItem.ToLower().Contains(searchText.ToLower()))
                .ToList();

            FilteredItems = new ObservableCollection<Item>(filteredList);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Item
    {
        public string NomeItem { get; set; } = string.Empty;
        public string ImagemItem { get; set; } = string.Empty;
        public string NomeCientifico { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Peso { get; set; } = string.Empty;
        public string Tamanho { get; set; } = string.Empty;
        public string Habitat { get; set; } = string.Empty;
        public string Dieta { get; set; } = string.Empty;
    }

}
