using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using QuickZeit.Core.ViewModels;

namespace QuickZeit.User.ViewModels
{
    public class HolidaysViewModel : ViewModelBase
    {
        private int _selectedYear;
        private ObservableCollection<PublicHoliday> _holidays;
        private List<int> _availableYears;
        private GermanState _selectedState;
        private List<GermanState> _availableStates;

        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged(nameof(SelectedYear));
                LoadHolidays();
            }
        }

        public ObservableCollection<PublicHoliday> Holidays
        {
            get
            {
                // Stelle sicher, dass Holidays nie null ist
                if (_holidays == null)
                {
                    _holidays = new ObservableCollection<PublicHoliday>();
                }
                return _holidays;
            }
            set
            {
                _holidays = value;
                OnPropertyChanged(nameof(Holidays));
            }
        }

        public List<int> AvailableYears
        {
            get => _availableYears;
            set
            {
                _availableYears = value;
                OnPropertyChanged(nameof(AvailableYears));
            }
        }

        public GermanState SelectedState
        {
            get => _selectedState;
            set
            {
                _selectedState = value;
                OnPropertyChanged(nameof(SelectedState));
                if (_selectedState != null)
                {
                    LoadHolidays();
                }
            }
        }

        public List<GermanState> AvailableStates
        {
            get => _availableStates;
            set
            {
                _availableStates = value;
                OnPropertyChanged(nameof(AvailableStates));
            }
        }

        public HolidaysViewModel()
        {
            
            _holidays = new ObservableCollection<PublicHoliday>();

            
            int currentYear = DateTime.Now.Year;
            AvailableYears = new List<int> { currentYear - 1, currentYear, currentYear + 1, currentYear + 2 };
            SelectedYear = currentYear;

            
            InitializeGermanStates();

            
            SelectedState = AvailableStates.FirstOrDefault(s => s.Code == "BW");

            // Feiertage laden (nur wenn SelectedState nicht null ist)
            if (SelectedState != null)
            {
                LoadHolidays();
            }
        }

        private void InitializeGermanStates()
        {
            AvailableStates = new List<GermanState>
            {
                new GermanState { Code = "BW", Name = "Baden-Württemberg" },
                new GermanState { Code = "BY", Name = "Bayern" },
                new GermanState { Code = "BE", Name = "Berlin" },
                new GermanState { Code = "BB", Name = "Brandenburg" },
                new GermanState { Code = "HB", Name = "Bremen" },
                new GermanState { Code = "HH", Name = "Hamburg" },
                new GermanState { Code = "HE", Name = "Hessen" },
                new GermanState { Code = "MV", Name = "Mecklenburg-Vorpommern" },
                new GermanState { Code = "NI", Name = "Niedersachsen" },
                new GermanState { Code = "NW", Name = "Nordrhein-Westfalen" },
                new GermanState { Code = "RP", Name = "Rheinland-Pfalz" },
                new GermanState { Code = "SL", Name = "Saarland" },
                new GermanState { Code = "SN", Name = "Sachsen" },
                new GermanState { Code = "ST", Name = "Sachsen-Anhalt" },
                new GermanState { Code = "SH", Name = "Schleswig-Holstein" },
                new GermanState { Code = "TH", Name = "Thüringen" }
            };

            SelectedState = AvailableStates.FirstOrDefault();
        }

        private void LoadHolidays()
        {
            if (SelectedState == null)
                return;

            // Stelle sicher, dass die Sammlung initialisiert ist
            if (Holidays == null)
            {
                Holidays = new ObservableCollection<PublicHoliday>();
            }
            else
            {
                Holidays.Clear();
            }

            // Bundesweite Feiertage (gelten in allen Bundesländern)
            var federalHolidays = new List<PublicHoliday>
            {
                new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 1, 1),
                    Name = "Neujahr",
                    DayOfWeek = new DateTime(SelectedYear, 1, 1).ToString("dddd", new CultureInfo("de-DE"))
                },
                new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 5, 1),
                    Name = "Tag der Arbeit",
                    DayOfWeek = new DateTime(SelectedYear, 5, 1).ToString("dddd", new CultureInfo("de-DE"))
                },
                new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 10, 3),
                    Name = "Tag der Deutschen Einheit",
                    DayOfWeek = new DateTime(SelectedYear, 10, 3).ToString("dddd", new CultureInfo("de-DE"))
                },
                new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 12, 25),
                    Name = "1. Weihnachtstag",
                    DayOfWeek = new DateTime(SelectedYear, 12, 25).ToString("dddd", new CultureInfo("de-DE"))
                },
                new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 12, 26),
                    Name = "2. Weihnachtstag",
                    DayOfWeek = new DateTime(SelectedYear, 12, 26).ToString("dddd", new CultureInfo("de-DE"))
                }
            };

            // Ostersonntag berechnen (zur Bestimmung der beweglichen Feiertage)
            DateTime easterSunday = CalculateEasterSunday(SelectedYear);

            // Bewegliche Feiertage (bundesweit)
            federalHolidays.Add(new PublicHoliday
            {
                Date = easterSunday.AddDays(-2),
                Name = "Karfreitag",
                DayOfWeek = easterSunday.AddDays(-2).ToString("dddd", new CultureInfo("de-DE"))
            });

            federalHolidays.Add(new PublicHoliday
            {
                Date = easterSunday.AddDays(1),
                Name = "Ostermontag",
                DayOfWeek = easterSunday.AddDays(1).ToString("dddd", new CultureInfo("de-DE"))
            });

            federalHolidays.Add(new PublicHoliday
            {
                Date = easterSunday.AddDays(39),
                Name = "Christi Himmelfahrt",
                DayOfWeek = easterSunday.AddDays(39).ToString("dddd", new CultureInfo("de-DE"))
            });

            federalHolidays.Add(new PublicHoliday
            {
                Date = easterSunday.AddDays(50),
                Name = "Pfingstmontag",
                DayOfWeek = easterSunday.AddDays(50).ToString("dddd", new CultureInfo("de-DE"))
            });

            // Bundesland-spezifische Feiertage
            var stateHolidays = new List<PublicHoliday>();

            // Heilige Drei Könige (BW, BY, ST)
            if (SelectedState.Code == "BW" || SelectedState.Code == "BY" || SelectedState.Code == "ST")
            {
                stateHolidays.Add(new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 1, 6),
                    Name = "Heilige Drei Könige",
                    DayOfWeek = new DateTime(SelectedYear, 1, 6).ToString("dddd", new CultureInfo("de-DE"))
                });
            }

            // Fronleichnam (BW, BY, HE, NW, RP, SL)
            if (SelectedState.Code == "BW" || SelectedState.Code == "BY" || SelectedState.Code == "HE" ||
                SelectedState.Code == "NW" || SelectedState.Code == "RP" || SelectedState.Code == "SL")
            {
                stateHolidays.Add(new PublicHoliday
                {
                    Date = easterSunday.AddDays(60),
                    Name = "Fronleichnam",
                    DayOfWeek = easterSunday.AddDays(60).ToString("dddd", new CultureInfo("de-DE"))
                });
            }

            // Mariä Himmelfahrt (BY [teilweise], SL)
            if (SelectedState.Code == "BY" || SelectedState.Code == "SL")
            {
                stateHolidays.Add(new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 8, 15),
                    Name = "Mariä Himmelfahrt",
                    DayOfWeek = new DateTime(SelectedYear, 8, 15).ToString("dddd", new CultureInfo("de-DE"))
                });

                if (SelectedState.Code == "BY")
                {
                    stateHolidays.Last().Name += " (nur in katholischen Gemeinden)";
                }
            }

            // Reformationstag (BB, MV, SN, ST, TH)
            if (SelectedState.Code == "BB" || SelectedState.Code == "MV" || SelectedState.Code == "SN" ||
                SelectedState.Code == "ST" || SelectedState.Code == "TH" || SelectedState.Code == "NI" ||
                SelectedState.Code == "HB" || SelectedState.Code == "HH" || SelectedState.Code == "SH")
            {
                stateHolidays.Add(new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 10, 31),
                    Name = "Reformationstag",
                    DayOfWeek = new DateTime(SelectedYear, 10, 31).ToString("dddd", new CultureInfo("de-DE"))
                });
            }

            // Allerheiligen (BW, BY, NW, RP, SL)
            if (SelectedState.Code == "BW" || SelectedState.Code == "BY" ||
                SelectedState.Code == "NW" || SelectedState.Code == "RP" || SelectedState.Code == "SL")
            {
                stateHolidays.Add(new PublicHoliday
                {
                    Date = new DateTime(SelectedYear, 11, 1),
                    Name = "Allerheiligen",
                    DayOfWeek = new DateTime(SelectedYear, 11, 1).ToString("dddd", new CultureInfo("de-DE"))
                });
            }

            // Buß- und Bettag (SN)
            if (SelectedState.Code == "SN")
            {
                // Buß- und Bettag ist am Mittwoch vor dem 23. November
                DateTime bussUndBettag = new DateTime(SelectedYear, 11, 23);
                while (bussUndBettag.DayOfWeek != DayOfWeek.Wednesday)
                {
                    bussUndBettag = bussUndBettag.AddDays(-1);
                }

                stateHolidays.Add(new PublicHoliday
                {
                    Date = bussUndBettag,
                    Name = "Buß- und Bettag",
                    DayOfWeek = bussUndBettag.ToString("dddd", new CultureInfo("de-DE"))
                });
            }

            // Alle Feiertage zusammenführen und nach Datum sortieren
            var allHolidays = federalHolidays.Concat(stateHolidays).OrderBy(h => h.Date).ToList();

            // Feiertage zur ObservableCollection hinzufügen
            foreach (var holiday in allHolidays)
            {
                Holidays.Add(holiday);
            }
        }

        // Berechnung des Ostersonntags nach dem Gaußschen Algorithmus
        private DateTime CalculateEasterSunday(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = year % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(year, month, day);
        }
    }

    public class PublicHoliday
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public string DayOfWeek { get; set; }
    }

    public class GermanState
    {
        public string Code { get; set; }
        public string Name { get; set; }

        // Überschreibe ToString, um einen Fallback zu haben
        public override string ToString()
        {
            return Name ?? Code ?? "Bundesland";
        }
    }
}