using Caliburn.Micro;
using Fleetique.Backend;
using Fleetique.Models;
using Fleetique.Utilities;
using maersk_bl_reader;
using maersk_bl_reader.Entities;
using MaterialDesignThemes.Wpf;
using SharedServices;
using SharedServices.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

using WpfBoilerPlate.Models;

namespace Fleetique.ViewModels
{
    public class CarrierViewModel : Screen
    {
        private BrowserBase browser;
        private IBLDownloader maerskBlDownloader;
        private readonly IFolderBrowserDialogService _folderService;
        private IBLInfoExtractor bLInfoExtractor;

        public CarrierViewModel(SimpleContainer container)
        {
            InitiateCarriers();
            this.log = container.GetInstance<LoggerService.ILogger>();
            this.browser = container.GetInstance<BrowserBase>();
            this.maerskBlDownloader = container.GetInstance<Backend.IBLDownloader>("Maersk");
            this.BLs = new UniqueObservableCollection<BL>();
            _folderService = container.GetInstance<IFolderBrowserDialogService>();
            this.bLInfoExtractor = container.GetInstance<IBLInfoExtractor>();
            SnackbarMessageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(5));


        }

        private void InitiateCarriers()
        {
            Carriers = new ObservableCollection<Carrier>
            {
                new Carrier { Name = "Maersk", Url = "https://www.maersk.com/" },
           //     new Carrier { Name = "Carrier 2", Url = "http://example.com/2" },
           //     new Carrier { Name = "Carrier 3", Url = "http://example.com/3" }
            };
        }

        private ObservableCollection<Carrier> carriers;

        public ObservableCollection<Carrier> Carriers
        {
            get { return carriers; }
            set { carriers = value; NotifyOfPropertyChange(() => Carriers); }
        }
        private UniqueObservableCollection<BL> bls;
        private SnackbarMessageQueue snackbarMessageQueue;

        public SnackbarMessageQueue SnackbarMessageQueue
        {
            get { return snackbarMessageQueue; }
            set { snackbarMessageQueue = value; NotifyOfPropertyChange(() => SnackbarMessageQueue); }
        }

        public UniqueObservableCollection<BL> BLs
        {
            get { return bls; }
            set { bls = value; NotifyOfPropertyChange(() => BLs); }
        }

        private string _selectedFolder;
        public string SelectedFolder
        {
            get => _selectedFolder;
            set
            {
                _selectedFolder = value;
                NotifyOfPropertyChange(() => SelectedFolder);
            }
        }
        private LoggerService.ILogger log;
        private Carrier selectedCarrier;

        public Carrier SelectedCarrier
        {
            get { return selectedCarrier; }
            set { selectedCarrier = value; NotifyOfPropertyChange(() => SelectedCarrier); }
        }
        public void OpenBrowser(Carrier selectedCarrier)
        {
            browser.OpenBrowser(selectedCarrier.Url);

        }

        public void Paste()
        {
            try
            {
                BLs.Clear();

                var clipboardText = Clipboard.GetText();
                var array = clipboardText.Split(new[] { "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in array)
                {
                    if (string.IsNullOrWhiteSpace(item)) continue;
                    var bls = item.Split(new[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                    if (bls.Length < 2)
                    {
                        log.Warning($"Invalid BL entry skipped: '{item}'");
                        BLs.Add(new BL() { Number = bls[0], Status = "NO SHIPMENT NUMBER" });
                        continue;
                    }
                    BLs.Add(new BL() { Number = bls[0], ShipmentNumber = bls[1] });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to paste BL numbers. Please ensure the clipboard contains valid data in the format: BLNumber<TAB>ShipmentNumber", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                log.Error("Failed to paste BL numbers from clipboard");
            }
        }

        public async Task DownloadOrignalBLAsync()
        {
            await DownloadDocument(DocumentType.BILL_OF_LADING);
        }
        public async Task DownloadWaybillAsync()
        {
            await DownloadDocument(DocumentType.WAY_BILL);
        }

        public async Task DownloadVerifyCopyAsync()
        {
            await DownloadDocument(DocumentType.VERIFY_COPY);
        }
        private async Task DownloadDocument(DocumentType documentType)
        {
            var accessInfo = browser.GetAccessInfo();
            log.Info($"Access Info Retrieved. Starting BL Download for {BLs.Count} BLs.");

            if (!BLs.Any())
            {
                log.Warning("No BLs to download.");
                return;
            }

            //var groups = BLs
            //    .Select((bl, index) => new { bl, index })
            //    .GroupBy(x => x.index / 10)
            //    .Select(g => g.Select(x => x.bl).ToList())
            //    .ToList();

            //log.Info($"BLs divided into {groups.Count} group(s) for downloading.");

            var availableDocuments = new List<DocumentDownloadResponse>();
            var unavailableDocuments = new List<DocumentDownloadResponse>();
            List<DownloadApiRequestDto> downloadRequests = BLs.Select(bl => new DownloadApiRequestDto
            {
                BlNo = bl.Number,
                ShipmentNo = bl.ShipmentNumber

            }).ToList();


            {
                var response = await maerskBlDownloader.Download(downloadRequests, documentType, accessInfo);



                //var contents = response.Content;
                availableDocuments.AddRange(response.Where(c => !string.IsNullOrEmpty(c.PdfContent)));
                unavailableDocuments.AddRange(response.Where(c => string.IsNullOrEmpty(c.PdfContent)));
            }

            //  var downloadPath = Directory.CreateDirectory("Downloads").CreateSubdirectory("");

            SaveDocuments(availableDocuments, documentType);
            UpdateUnavailableDocuments(unavailableDocuments);
            PlayCompletionSound();
        }

        private void PlayCompletionSound()
        {
            try
            {
                var soundPath = Path.Combine(
      AppDomain.CurrentDomain.BaseDirectory,
      "Resources",
      "Completed.wav");

                var player = new SoundPlayer(soundPath);
            }
            catch (Exception ex)
            {
                log.Error("Failed to play completion sound");
            }
        }

        private void SaveDocuments(List<DocumentDownloadResponse> documents, DocumentType documentType)
        {
            var path = Directory.
                CreateDirectory("Downloads").
                CreateSubdirectory(documentType.ToApiString()).
                FullName;


            foreach (var doc in documents)
            {
                var bl = BLs.FirstOrDefault(b => b.Number == doc.BolNumber);
                if (bl == null) continue;

                var filePath = Path.Combine(path, $"{doc.BolNumber}.pdf");
                File.WriteAllBytes(filePath, Convert.FromBase64String(doc.PdfContent));
                bl.Status = "Downloaded";
                log.Info($"Downloaded BL {doc.BolNumber} to {filePath}");
            }
            SnackbarMessageQueue.Enqueue("Download completed. Please check the downloads folder");
        }

        private void UpdateUnavailableDocuments(List<DocumentDownloadResponse> documents)
        {
            foreach (var doc in documents)
            {
                var bl = BLs.FirstOrDefault(b => b.Number == doc.BolNumber);
                if (bl == null) continue;

                bl.Status = "Not Available";
                log.Warning($"BL {doc.BolNumber} not available: {doc.ErrorMessage}");
            }
        }
        public void CloseBrowser()
        {
            browser.CloseBrowser();
        }

        public void ExtractBLInfo()
        {
            List<BillOfLading> extractedBLs = new List<BillOfLading>();
            System.Windows.Forms.FolderBrowserDialog folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            folderBrowserDialog.ShowDialog();
            if (string.IsNullOrEmpty(folderBrowserDialog.SelectedPath))
            {
                log.Warning("No folder selected for BL extraction.");
                return;
            }
            try
            {
                string[] files = Directory.GetFiles(folderBrowserDialog.SelectedPath, "*.pdf");

                foreach (var file in files)
                {
                    try
                    {
                        var blInfo = bLInfoExtractor.ExtractBLInfo(file);

                        extractedBLs.Add(blInfo);
                    }
                    catch (Exception ex)
                    {
                        log.Error($"Failed to extract BL info from file {file}: {ex.Message}");
                    }
                }

                JsonFileHelper.SaveBillOfLadingsToJson(extractedBLs, Path.Combine(folderBrowserDialog.SelectedPath, "ExtractedBLs.json"));
                MessageBox.Show($"Extraction completed. {extractedBLs.Count} BLs extracted and saved to ExtractedBLs.json", "Extraction Completed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                log.Error($"Failed to extract BL info: {ex.Message}");
            }
        }
    }
}
