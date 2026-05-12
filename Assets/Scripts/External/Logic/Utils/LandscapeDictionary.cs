using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace GameCore
{
    public class LandscapeDictionary
    {
        private static LandscapeDictionary _instance;
        private readonly Dictionary<int, LandscapeType[,]> _landscapesById;

        private static int _landscapeSize = 7;

        public static LandscapeDictionary Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new LandscapeDictionary();

                return _instance;
            }
        }

        private LandscapeDictionary()
        {
            _landscapesById = new Dictionary<int, LandscapeType[,]>();
        }

        /// <summary>
        /// Загрузить ландшафты из JSON-строки.
        /// Вызывается снаружи (из Unity, сервера, тестов).
        /// </summary>
        public void LoadFromJsonString(string jsonText)
        {
            if (string.IsNullOrWhiteSpace(jsonText))
                throw new ArgumentException("JSON text is null or empty", nameof(jsonText));

            LandscapeDataCollection collection;

            try
            {
                using (var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(jsonText)))
                {
                    var serializer = new DataContractJsonSerializer(typeof(LandscapeDataCollection));
                    collection = (LandscapeDataCollection)serializer.ReadObject(ms);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ошибка десериализации LandscapeDataCollection", ex);
            }

            if (collection?.cards == null)
                return;

            foreach (var cardData in collection.cards)
            {
                if (!_landscapesById.ContainsKey(cardData.id))
                {
                    _landscapesById.Add(cardData.id, GameUtils.ParseLandscape(cardData.landscape));
                }
            }
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Не найден файл с ландшафтом", filePath);

            string jsonText = File.ReadAllText(filePath);
            LoadFromJsonString(jsonText);
        }

        public LandscapeType[,] GetLandscapeById(int id)
        {
            if (_landscapesById.TryGetValue(id, out LandscapeType[,] landscape))
            {
                return landscape;
            }

            return new LandscapeType[_landscapeSize, _landscapeSize];
        }
    }


    [DataContract]
    public class LandscapeData
    {
        [DataMember(Name = "id")]
        public int id { get; set; }

        [DataMember(Name = "landscape")]
        public string landscape { get; set; }
    }

    [DataContract]
    public class LandscapeDataCollection
    {
        [DataMember(Name = "cards")]
        public LandscapeData[] cards { get; set; }
    }
}
