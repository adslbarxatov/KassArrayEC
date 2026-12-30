using System;
using System.Collections.Generic;
using System.IO;

namespace RD_AAOW
	{
	/// <summary>
	/// Флаги особенностей моделей ККТ
	/// </summary>
	public enum KKTSerialFlags
		{
		/// <summary>
		/// Неточно известный ЗН
		/// </summary>
		SerialIsSuppositive = 0x00,

		/// <summary>
		/// Точно известный ЗН
		/// </summary>
		SerialIsKnown = 0x01,

		/// <summary>
		/// Модель имеет то же название в реестре (не порождает отдельной строки),
		/// но сигнатура ЗН и реализация отличаются
		/// </summary>
		DifferentImplementations = 0x02,

		/// <summary>
		/// Модель изменила название (отсутствует в реестре, но технически не исключена из него)
		/// </summary>
		NameChanged = 0x04,

		/// <summary>
		/// Для модели неизвестна сигнатура ЗН
		/// </summary>
		UnknownSignature = 0x08,

		/// <summary>
		/// Модель исключена из реестра
		/// </summary>
		RemovedFromRegistry = 0x10,

		/// <summary>
		/// Модель подлежит исключению из реестра
		/// </summary>
		ShouldBeRemovedFromRegistry = 0x20,

		/// <summary>
		/// Модель подлежит исключению из реестра в связи с отсутствием поддержки
		/// актуальных версий ФФД (извлекается косвенным путём)
		/// </summary>
		DoesntSupportActualFFD = 0x8000,
		}

	/// <summary>
	/// Доступные статусы поддержки ФФД
	/// </summary>
	public enum FFDSupportStates
		{
		/// <summary>
		/// Статус не задан
		/// </summary>
		None = 0x00000000,

		/// <summary>
		/// ФФД 1.0 поддерживается
		/// </summary>
		Supported10 = 0x00000001,

		/// <summary>
		/// ФФД 1.05 поддерживается
		/// </summary>
		Supported105 = 0x00000002,

		/// <summary>
		/// ФФД 1.1 поддерживается
		/// </summary>
		Supported11 = 0x00000004,

		/// <summary>
		/// ФФД 1.2 поддерживается
		/// </summary>
		Supported12 = 0x00000008,

		/// <summary>
		/// ФФД 1.0 не поддерживается
		/// </summary>
		Unsupported10 = 0x00000100,

		/// <summary>
		/// ФФД 1.05 не поддерживается
		/// </summary>
		Unsupported105 = 0x00000200,

		/// <summary>
		/// ФФД 1.1 не поддерживается
		/// </summary>
		Unsupported11 = 0x00000400,

		/// <summary>
		/// ФФД 1.2 не поддерживается
		/// </summary>
		Unsupported12 = 0x00000800,

		/// <summary>
		/// ФФД 1.0 планируется
		/// </summary>
		Planned10 = 0x00010000,

		/// <summary>
		/// ФФД 1.05 планируется
		/// </summary>
		Planned105 = 0x00020000,

		/// <summary>
		/// ФФД 1.1 планируется
		/// </summary>
		Planned11 = 0x00040000,

		/// <summary>
		/// ФФД 1.2 планируется
		/// </summary>
		Planned12 = 0x00080000,
		}

	/// <summary>
	/// Доступные типы бумаги для принтеров ККТ
	/// </summary>
	public enum KKTPaperTypes
		{
		/// <summary>
		/// 57 мм термо
		/// </summary>
		Termo57 = 5,

		/// <summary>
		/// 80 мм термо
		/// </summary>
		Termo80 = 8,

		/// <summary>
		/// 69 мм без термослоя
		/// </summary>
		NonTermo69 = 6,

		/// <summary>
		/// Зависит от принтера
		/// </summary>
		DependsOnPrinter = 1,

		/// <summary>
		/// Не используется
		/// </summary>
		NotUsed = 0,

		/// <summary>
		/// Неизвестный тип бумаги
		/// </summary>
		Unknown = -1,
		}

	/// <summary>
	/// Доступные типы устройств ККТ
	/// </summary>
	public enum KKTDeviceTypes
		{
		/// <summary>
		/// Фискальный регистратор
		/// </summary>
		Printer = 1,

		/// <summary>
		/// Смарт-терминал
		/// </summary>
		Terminal = 2,

		/// <summary>
		/// Клавиатурная модель
		/// </summary>
		Buttons = 0,

		/// <summary>
		/// Подключаемый модуль (ФА, ФС)
		/// </summary>
		Module = 3,

		/// <summary>
		/// Нет сведений о типе устройства
		/// </summary>
		Unknown = -1,
		}

	/// <summary>
	/// Доступные типы питания ККТ
	/// </summary>
	public enum KKTAccTypes
		{
		/// <summary>
		/// Сеть или адаптер питания
		/// </summary>
		Line = 0,

		/// <summary>
		/// Аккумулятор + сеть или адаптер питания
		/// </summary>
		Accumulator = 1,

		/// <summary>
		/// Нет сведений о типе питания
		/// </summary>
		Unknown = -1,
		}

	/// <summary>
	/// Класс предоставляет сведения о моделях ККТ
	/// </summary>
	public class KKTSerial
		{
		// Параметры ККТ
		private List<string> names = [];
		private List<uint> serialLengths = [];
		private List<string> serialSamples = [];
		private List<uint> serialOffsets = [];
		private List<FFDSupportStates> ffdSupport = [];
		private List<KKTSerialFlags> serialFlags = [];
		private List<string> serialVersions = [];
		private List<KKTPaperTypes> serialPaperWidths = [];
		private List<byte> serialPaperLengths = [];
		private List<string> serialTSPI = [];
		private List<KKTDeviceTypes> serialDeviceTypes = [];
		private List<KKTAccTypes> serialAccTypes = [];

		// Таблица регионов
		private List<string> regions = [];

		// Таблица статистики
		private uint[] registryStats = [
			0,	// 0. Всего
			0,	// 1. Известные сигнатуры
			0,	// 2. Точно известные сигнатуры
			0,	// 3. Исключены из реестра
			0,	// 4. Поддерживаются ТС ПИоТ
			0,	// 5. Не поддерживают актуальные версии ФФД
			0, 0, 0, 0,	// 6-9. Поддержка ФФД
			];
		private const byte statsTotal = 0;
		private const byte statsKnownSignatures = 1;
		private const byte statsPreciseSignatures = 2;
		private const byte statsExcluded = 3;
		private const byte statsSupportTSPI = 4;
		private const byte statsDontSupport12 = 5;
		private const byte ffdStatsBase = 6;

		/*// Псевдонимы ТС ПИоТ*/
		// https://честныйзнак.рф/upload/Реестр_технических_средств_получения_информации_о_товаре.pdf
		/*private const string tspiAliases =
			"ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
			"abcdefghijklmnopqrstuvwxyz";*/

		// Смещение поиска по ККТ
		private int lastSearchOffset = 0;

		/// <summary>
		/// Конструктор. Инициализирует таблицу
		/// </summary>
		public KKTSerial ()
			{
			// Получение файла ТСПИ
#if !ANDROID
			byte[] tspiData = KassArrayDBResources.TSPI;
#else
			byte[] tspiData = RD_AAOW.Properties.Resources.TSPI;
#endif
			string buf = RDGenerics.GetEncoding (RDEncodings.UTF8).GetString (tspiData);
			StringReader SR = new StringReader (buf);

			// Карта индексов ТС ПИоТ
			List<string[]> tspiValues2 = [];

			string str;
			char[] splitter = ['\t'];

			while (!string.IsNullOrWhiteSpace (str = SR.ReadLine ()))
				tspiValues2.Add (str.Split (splitter, StringSplitOptions.RemoveEmptyEntries));

			SR.Close ();

			// Сборка псевдонимов
			string tspiAliases = "";
			for (int i = 0; i < tspiValues2.Count; i++)
				tspiAliases += tspiValues2[i][1];

			// Получение файла заводских номеров и моделей
#if !ANDROID
			byte[] data = KassArrayDBResources.KKTSN;
#else
			byte[] data = RD_AAOW.Properties.Resources.KKTSN;
#endif
			buf = RDGenerics.GetEncoding (RDEncodings.UTF8).GetString (data);
			SR = new StringReader (buf);

			const byte fieldName = 0;
			const byte fieldVersion = 1;

			const byte fieldType = 2;
			const byte fieldTypePrinter = 0;
			const byte fieldTypeDevice = 3;
			const byte fieldTypePower = 4;

			const byte fieldTSPI = 3;
			const byte fieldFFD = 4;
			const byte fieldFlags = 5;
			const byte fieldSNLength = 6;
			const byte fieldSNSignature = 7;
			const byte fieldSNOffset = 8;

			// Чтение параметров
			SR.ReadLine ();	// Заголовок
			while (!string.IsNullOrWhiteSpace (str = SR.ReadLine ()))
				{
				string[] values = str.Split (splitter, StringSplitOptions.RemoveEmptyEntries);

				// Защита
				if (values.Length < fieldFlags + 1)
					throw new Exception ("Invalid data at point 1, debug is required");

				if (values[fieldType].Length < 5)
					throw new Exception ("Invalid data at point 3, debug is required");

				// Флаги (дополняются и прописываются ниже)
				KKTSerialFlags flags = (KKTSerialFlags)uint.Parse (values[fieldFlags],
					RDGenerics.HexNumberStyle);

				// > Общее число моделей
				if (!flags.HasFlag (KKTSerialFlags.DifferentImplementations))
					registryStats[statsTotal]++;

				// Поддержка ФФД
				FFDSupportStates state = FFDSupportStates.None;
				for (int i = 0; i < ffdNames.Length; i++)
					{
					switch (values[fieldFFD][i])
						{
						case 'S':
							state |= (FFDSupportStates)(1 << i);

							// > Поддержка ФФД
							if (!flags.HasFlag (KKTSerialFlags.DifferentImplementations) &&
								!flags.HasFlag (KKTSerialFlags.NameChanged))
								registryStats[ffdStatsBase + i]++;
							break;

						case 'U':
							state |= (FFDSupportStates)((1 << i) << 8);
							break;

						case 'P':
							state |= (FFDSupportStates)((1 << i) << 16);
							break;

						default:
							throw new Exception ("Invalid data at point 2, debug is required");
						}
					}

				names.Add (values[fieldName]);
				serialVersions.Add (values[fieldVersion]);

				// Параметры принтера
				switch (values[fieldType][fieldTypePrinter])
					{
					case '?':
						serialPaperWidths.Add (KKTPaperTypes.Unknown);
						serialPaperLengths.Add (0);
						break;

					case 'P':
						serialPaperWidths.Add (KKTPaperTypes.DependsOnPrinter);
						serialPaperLengths.Add (0);
						break;

					case 'N':
						serialPaperWidths.Add (KKTPaperTypes.NotUsed);
						serialPaperLengths.Add (0);
						break;

					default:
						uint paper = uint.Parse (values[fieldType].Substring (0, 3));
						serialPaperWidths.Add ((KKTPaperTypes)(paper / 100));
						serialPaperLengths.Add ((byte)(paper % 100));
						break;
					}

				// Тип устройства
				switch (values[fieldType][fieldTypeDevice])
					{
					case '?':
						serialDeviceTypes.Add (KKTDeviceTypes.Unknown);
						break;

					case 'B':
						serialDeviceTypes.Add (KKTDeviceTypes.Buttons);
						break;

					case 'R':
						serialDeviceTypes.Add (KKTDeviceTypes.Printer);
						break;

					case 'T':
						serialDeviceTypes.Add (KKTDeviceTypes.Terminal);
						break;

					case 'M':
						serialDeviceTypes.Add (KKTDeviceTypes.Module);
						break;

					default:
						throw new Exception ("Invalid data at point 4, debug is required");
					}

				// Питание
				switch (values[fieldType][fieldTypePower])
					{
					case '?':
						serialAccTypes.Add (KKTAccTypes.Unknown);
						break;

					case 'A':
						serialAccTypes.Add (KKTAccTypes.Accumulator);
						break;

					case 'L':
						serialAccTypes.Add (KKTAccTypes.Line);
						break;

					default:
						throw new Exception ("Invalid data at point 5, debug is required");
					}

				// Заводской номер
				if (!flags.HasFlag (KKTSerialFlags.UnknownSignature))
					{
					serialLengths.Add (uint.Parse (values[fieldSNLength]));
					if (maxSNLength < serialLengths[serialLengths.Count - 1])
						maxSNLength = serialLengths[serialLengths.Count - 1];

					serialSamples.Add (values[fieldSNSignature]);
					serialOffsets.Add (uint.Parse (values[fieldSNOffset]));

					// > Все известные сигнатуры
					if (!flags.HasFlag (KKTSerialFlags.NameChanged))
						registryStats[statsKnownSignatures]++;
					}
				else
					{
					serialLengths.Add (0);
					serialSamples.Add ("\x2");
					serialOffsets.Add (0);
					}

				ffdSupport.Add (state);
				if (!state.HasFlag (FFDSupportStates.Supported12))
					{
					flags |= KKTSerialFlags.DoesntSupportActualFFD;
					registryStats[statsDontSupport12]++;
					}
				serialFlags.Add (flags);

				// > Точно известные сигнатуры
				if (flags.HasFlag (KKTSerialFlags.SerialIsKnown) &&
					!flags.HasFlag (KKTSerialFlags.NameChanged))
					registryStats[statsPreciseSignatures]++;

				// > Исключённые из реестра
				if (flags.HasFlag (KKTSerialFlags.RemovedFromRegistry))
					registryStats[statsExcluded]++;

				// ТС ПИоТ
				switch (values[fieldTSPI])
					{
					case "?":
						serialTSPI.Add ("отсутствуют");
						break;

					case "!":
						serialTSPI.Add ("не поддерживаются");
						break;

					default:
						string tsLine = "";
						for (int t = 0; t < values[fieldTSPI].Length; t++)
							{
							int idx = tspiAliases.IndexOf (values[fieldTSPI][t]);
							string tsName = tspiValues2[idx][2];

							if (values[fieldTSPI].Length > 1)
								tsLine += (RDLocale.RN + "    ");
							tsLine += tsName;
							}

						serialTSPI.Add (tsLine);

						// > Имеющие ТС ПИоТ
						if (!flags.HasFlag (KKTSerialFlags.DifferentImplementations) &&
							!flags.HasFlag (KKTSerialFlags.NameChanged))
							registryStats[statsSupportTSPI]++;
						break;
					}
				}

			// Завершено
			SR.Close ();

			// Получение файла регионов
#if !ANDROID
			byte[] data2 = KassArrayDBResources.Regions;
#else
			byte[] data2 = RD_AAOW.Properties.Resources.Regions;
#endif
			buf = RDGenerics.GetEncoding (RDEncodings.UTF8).GetString (data2);
			SR = new StringReader (buf);

			// Чтение параметров
			while ((str = SR.ReadLine ()) != null)
				regions.Add (str == "-" ? "" : str);

			// Завершено
			SR.Close ();
			}

		/// <summary>
		/// Метод возвращает название региона по коду ИНН
		/// </summary>
		/// <param name="INN">ИНН пользователя</param>
		/// <returns>Возвращает название региона</returns>
		public string GetRegionName (string INN)
			{
			// Контроль
			const string ur = "неизвестный регион";
			if (INN.Length < 2)
				return ur;

			// Извлечение индекса
			int number;
			try
				{
				number = int.Parse (INN.Substring (0, 2)) - 1;
				}
			catch
				{
				return ur;
				}

			// Контроль
			if ((number < 0) || (number >= regions.Count) || string.IsNullOrWhiteSpace (regions[number]))
				return ur;

			// Успешно
			return regions[number];
			}

		/// <summary>
		/// Метод возвращает модель ККТ по её заводскому номеру
		/// </summary>
		/// <param name="KKTSerialNumber">Заводской номер ККТ</param>
		public string GetKKTModel (string KKTSerialNumber)
			{
			int i = FindKKT (KKTSerialNumber);
			if (i < 0)
				{
				lastKKTSearchResult = false;
				return "неизвестная модель ККТ";
				}

			lastKKTSearchResult = true;
			lastSearchOffset = i;
			return names[i] + (serialFlags[i].HasFlag (KKTSerialFlags.SerialIsKnown) ? "" : " (неточно)");
			}

		/// <summary>
		/// Возвращает результат последнего вызова метода GetKKTModel:
		/// - true, если модель была найдена
		/// - false в противном случае
		/// </summary>
		public bool LastKKTSearchResult
			{
			get
				{
				return lastKKTSearchResult;
				}
			}
		private bool lastKKTSearchResult = false;

		// Поиск ККТ по фрагментам ЗН
		private int FindKKT (string KKTSerialNumber)
			{
			if (KKTSerialNumber.StartsWith ('\x1'))
				return int.Parse (KKTSerialNumber.Substring (1));

			for (int i = 0; i < names.Count; i++)
				{
				if (!serialFlags[i].HasFlag (KKTSerialFlags.NameChanged) &&
					(KKTSerialNumber.Length == serialLengths[i]) &&
					KKTSerialNumber.Substring ((int)serialOffsets[i]).StartsWith (serialSamples[i]))
					return i;
				}

			return -1;
			}

		/// <summary>
		/// Метод возвращает характеристики ККТ, найденной при последнем поиске
		/// </summary>
		/// <returns>Возвращает строку с описанием ККТ</returns>
		public string GetKKTDescription ()
			{
			// Общие сведения
			int i = lastSearchOffset;
			string res = "Модель ККТ: " + names[i] + RDLocale.RN + "Статус: ";

			// Поддержка ФФД
			string s = "";
			string us = "";
			FFDSupportStates state = ffdSupport[i];

			for (int j = 0; j < ffdNames.Length; j++)
				{
				if (state.HasFlag ((FFDSupportStates)(1 << j)))
					s += (ffdNames[j] + " ");
				else if (state.HasFlag ((FFDSupportStates)((1 << j) << 8)))
					us += (ffdNames[j] + " ");
				else if (state.HasFlag ((FFDSupportStates)((1 << j) << 16)))
					s += (ffdNames[j] + "&(план) ");
				}

			if (string.IsNullOrEmpty (s))
				s = "только&1.0";
			if (string.IsNullOrEmpty (us))
				us = "нет";

			// Состояние в реестре ФНС
			if (serialFlags[i].HasFlag (KKTSerialFlags.RemovedFromRegistry))
				res += "! исключена из реестра ФНС !";
			else if (serialFlags[i].HasFlag (KKTSerialFlags.ShouldBeRemovedFromRegistry))
				res += "! может быть исключена из реестра ФНС в ближайшее время !";
			else if (serialFlags[i].HasFlag (KKTSerialFlags.DoesntSupportActualFFD))
				res += "! подлежит исключению из реестра ФНС с 1 сентября 2027 года !";
			else
				res += "присутствует в реестре ФНС";

			res += (RDLocale.RNRN + "Тип устройства: ");
			switch (serialDeviceTypes[i])
				{
				case KKTDeviceTypes.Buttons:
					res += "клавиатурная ККТ";
					break;

				case KKTDeviceTypes.Module:
					res += "подключаемый / встраиваемый модуль";
					break;

				case KKTDeviceTypes.Printer:
					res += "фискальный регистратор";
					break;

				case KKTDeviceTypes.Terminal:
					res += "смарт-терминал";
					break;

				default:
				case KKTDeviceTypes.Unknown:
					res += "(нет сведений)";
					break;
				}

			res += (RDLocale.RN + "  Питание: ");
			switch (serialAccTypes[i])
				{
				case KKTAccTypes.Accumulator:
					res += "аккумулятор + сеть / адаптер";
					break;

				case KKTAccTypes.Line:
					res += "только сеть / адаптер";
					break;

				default:
				case KKTAccTypes.Unknown:
					res += "(нет сведений)";
					break;
				}

			res += (RDLocale.RNRN + "Актуальная версия ПО: " + serialVersions[i] + RDLocale.RN);

			// Поддержка ФФД
			res += ("  Поддерживаемые ФФД: " + s.Trim ().Replace (" ", ", ").Replace ("&", " ") + RDLocale.RN);
			res += ("  Неподдерживаемые ФФД: " + us.Trim ().Replace (" ", ", ") + RDLocale.RN);
			res += ("  Совместимые ТС ПИоТ: " + serialTSPI[i] + RDLocale.RNRN);

			// Чековая лента
			res += "Чековая лента: ";
			bool addLength = true;
			switch (serialPaperWidths[i])
				{
				case KKTPaperTypes.DependsOnPrinter:
					res += "зависит от печатающего устройства";
					addLength = false;
					break;

				case KKTPaperTypes.Unknown:
					res += "(нет сведений)";
					addLength = false;
					break;

				case KKTPaperTypes.NotUsed:
					res += "не используется";
					addLength = false;
					break;

				case KKTPaperTypes.Termo57:
					res += "57 мм, термо";
					break;

				case KKTPaperTypes.Termo80:
					res += "80 мм, термо";
					break;

				case KKTPaperTypes.NonTermo69:
					res += "69 мм, без термослоя";
					break;
				}

			if (addLength)
				res += (RDLocale.RN + "  Намотка, точно помещающаяся в принтер, метров: " +
					serialPaperLengths[i].ToString ());

			// Готово
			return res;
			}
		private static string[] ffdNames = ["1.0", "1.05", "1.1", "1.2"];

		/// <summary>
		/// Метод выполняет поиск по известным моделям ККТ и возвращает сигнатуру ЗН в случае успеха
		/// </summary>
		/// <param name="KKTModel">Часть или полное название модели ККТ</param>
		/// <param name="Continue">Флаг продолжения поиска в порядке следования моделей</param>
		/// <returns>Сигнатура ЗН или пустая строка в случае отсутствия результатов.
		/// При неизвестной сигнатуре ЗН возвращает номер модели в списке с префиксом U+0001</returns>
		public string FindSignatureByName (string KKTModel, bool Continue)
			{
			// Защита
			if (string.IsNullOrWhiteSpace (KKTModel))
				return "";

			if (!Continue)
				lastSearchOffset = 0;
			else
				lastSearchOffset++;

			// Поиск в названиях
			string model = KKTModel.ToLower ();
			int i;
			for (i = 0; i < names.Count; i++)
				{
				if (names[(i + lastSearchOffset) % names.Count].ToLower ().Contains (model))
					break;
				}

			// Не найдено
			if (i >= names.Count)
				return "";

			// Найдено
			lastSearchOffset = (i + lastSearchOffset) % names.Count;
			i = lastSearchOffset;

			return "\x1" + i.ToString ();
			}

		/// <summary>
		/// Возвращает максимально возможную длину заводского номера
		/// </summary>
		public uint MaxSerialNumberLength
			{
			get
				{
				return maxSNLength;
				}
			}
		private uint maxSNLength = 0;

		/// <summary>
		/// Возвращает статистику по базе ЗН ККТ
		/// </summary>
		public string RegistryStats
			{
			get
				{
				uint tsPart = 100 * registryStats[statsSupportTSPI] / registryStats[ffdStatsBase + 3];

				string res = "Моделей ККТ в реестре ФНС" + RDLocale.RN +
					"(на " + RDGenerics.BuildDateTime + "): " +
					registryStats[statsTotal].ToString () + RDLocale.RNRN;
				res += "Из них поддерживают:" + RDLocale.RN;

				for (int i = 0; i < ffdNames.Length; i++)
					res += "  ФФД " + ffdNames[i] + ": " +
						registryStats[ffdStatsBase + i].ToString () + RDLocale.RN;

				res += "    из них имеют ТС ПИоТ: " +
					registryStats[statsSupportTSPI].ToString () + " (" +
					tsPart.ToString () + "%)" + RDLocale.RN;

				res += RDLocale.RN + "Известно сигнатур ЗН: " +
					registryStats[statsKnownSignatures] + RDLocale.RN;
				res += "  из них – точно: " + registryStats[statsPreciseSignatures] + RDLocale.RN;

				res += RDLocale.RN + "Исключены из реестра: " +
					registryStats[statsExcluded];
				res += RDLocale.RN + "Подлежат исключению " + RDLocale.RN +
					"с 1 сентября 2027 года: " + registryStats[statsDontSupport12];

				return res;
				}
			}

		/// <summary>
		/// Метод возвращает последнюю версию ПО ККТ по её заводскому номеру
		/// </summary>
		/// <param name="KKTSerialNumber">Заводской номер ККТ</param>
		/// <returns>Возвращает строку с версией или пустую строку, если ККТ не была найдена</returns>
		public string GetSoftwareVersion (string KKTSerialNumber)
			{
			int i = FindKKT (KKTSerialNumber);
			if (i < 0)
				return "";

			return serialVersions[i];
			}

		/// <summary>
		/// Метод возвращает список моделей ККТ, доступных для регистрации
		/// </summary>
		public string[] EnumerateAvailableModels ()
			{
			List<string> models = [];
			for (int i = 0; i < names.Count; i++)
				if (!serialFlags[i].HasFlag (KKTSerialFlags.DifferentImplementations) &&
					!serialFlags[i].HasFlag (KKTSerialFlags.NameChanged) &&
					!serialFlags[i].HasFlag (KKTSerialFlags.RemovedFromRegistry))
					models.Add (names[i]);
			// DoesntSupportActualFFD тоже скоро могут оказаться здесь

			return models.ToArray ();
			}

		/// <summary>
		/// Метод возвращает список регионов РФ
		/// </summary>
		public string[] EnumerateAvailableRegions ()
			{
			List<string> regs = [];
			for (int i = 0; i < regions.Count; i++)
				if (!string.IsNullOrWhiteSpace (regions[i]))
					regs.Add ((i + 1).ToString ("D2") + " – " + regions[i]);

			return regs.ToArray ();
			}
		}
	}
