using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using CmlLib.Core.Auth.Microsoft.Sessions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using Microsoft.Win32;
using ECLauncher.Services;

namespace ECLauncher;

public sealed class PlayerProfileWindow : Window
{
    private readonly string _username;
    private readonly MSession? _session;
    private readonly HttpClient _skinHttpClient = new() { Timeout = TimeSpan.FromSeconds(6) };
    private readonly CancellationTokenSource _skinLoadCancellation = new();
    private readonly PlayerStatisticsService _statistics;
    private readonly IReadOnlyDictionary<string, string> _experienceNames;
    private readonly Viewport3D _viewport;
    private readonly Model3DGroup _avatar = new();
    private readonly AxisAngleRotation3D _rotation = new(new Vector3D(0, 1, 0), -18);
    private readonly TextBlock _skinStatus;
    private Point _dragOrigin;
    private double _dragAngle = -18;
    private bool _dragging;
    private BitmapSource? _skin;

    public PlayerProfileWindow(
        string username,
        PlayerStatisticsService statistics,
        IReadOnlyDictionary<string, string> experienceNames,
        MSession? session)
    {
        _username = string.IsNullOrWhiteSpace(username) ? "Jugador" : username;
        _statistics = statistics;
        _experienceNames = experienceNames;
        _session = session;

        Title = "Perfil del jugador";
        Width = 820;
        Height = 570;
        MinWidth = 720;
        MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brush("#0A111B");
        Foreground = Brush("#F2F5F8");
        FontFamily = new FontFamily("Segoe UI Variable");

        var root = new Grid { Margin = new Thickness(24) };
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.85, GridUnitType.Star) });
        root.ColumnDefinitions[1].MinWidth = 250;

        var viewer = new Border
        {
            Background = Brush("#111B27"),
            BorderBrush = Brush("#243342"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            ClipToBounds = true
        };
        _viewport = new Viewport3D
        {
            Camera = new PerspectiveCamera(new Point3D(0, 1.15, 4.4), new Vector3D(0, -0.1, -4.4),
                new Vector3D(0, 1, 0), 42),
            ClipToBounds = true
        };
        viewer.Child = _viewport;
        Grid.SetColumn(viewer, 0);
        root.Children.Add(viewer);

        var rotation = new RotateTransform3D(_rotation, new Point3D(0, 1.05, 0));
        var avatarVisual = new ModelVisual3D { Content = _avatar, Transform = rotation };
        var scene = new Model3DGroup();
        scene.Children.Add(new AmbientLight(Color.FromRgb(170, 180, 195)));
        scene.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1, -2, -3)));
        _viewport.Children.Add(new ModelVisual3D { Content = scene });
        _viewport.Children.Add(avatarVisual);
        _viewport.MouseLeftButtonDown += Viewer_MouseDown;
        _viewport.MouseLeftButtonUp += Viewer_MouseUp;
        _viewport.MouseMove += Viewer_MouseMove;

        var details = new StackPanel { Margin = new Thickness(24, 4, 0, 4) };
        Grid.SetColumn(details, 1);
        root.Children.Add(details);
        details.Children.Add(new TextBlock
        {
            Text = "PERFIL DEL JUGADOR", FontSize = 10, FontWeight = FontWeights.Bold,
            Foreground = Brush("#8FA5B8")
        });
        details.Children.Add(new TextBlock
        {
            Text = _username, FontSize = 27, FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 8, 0, 20)
        });
        details.Children.Add(new TextBlock
        {
            Text = "Tu personaje", FontSize = 13, FontWeight = FontWeights.SemiBold
        });
        details.Children.Add(new TextBlock
        {
            Text = "Arrastra el modelo para girarlo. Puedes cargar una skin PNG de Minecraft.",
            TextWrapping = TextWrapping.Wrap, FontSize = 11, Foreground = Brush("#92A0AE"),
            Margin = new Thickness(0, 6, 0, 12)
        });
        var skinActions = new StackPanel { Orientation = Orientation.Horizontal };
        var changeSkin = new Button { Content = "Subir skin", Padding = new Thickness(12, 9, 12, 9), HorizontalAlignment = HorizontalAlignment.Left };
        changeSkin.Click += ChangeSkin_Click;
        skinActions.Children.Add(changeSkin);
        var refreshSkin = new Button { Content = "Actualizar", Padding = new Thickness(12, 9, 12, 9), Margin = new Thickness(8, 0, 0, 0) };
        refreshSkin.Click += async (_, _) => await LoadOnlineSkinAsync(forceRefresh: true);
        skinActions.Children.Add(refreshSkin);
        details.Children.Add(skinActions);
        _skinStatus = new TextBlock
        {
            Text = "Modelo de vista previa", FontSize = 10, Foreground = Brush("#92A0AE"),
            Margin = new Thickness(0, 8, 0, 18), TextWrapping = TextWrapping.Wrap
        };
        details.Children.Add(_skinStatus);
        details.Children.Add(new Border { Height = 1, Background = Brush("#243342"), Margin = new Thickness(0, 0, 0, 15) });
        details.Children.Add(new TextBlock
        {
            Text = "TIEMPO DE JUEGO", FontSize = 10, FontWeight = FontWeights.Bold,
            Foreground = Brush("#8FA5B8")
        });
        foreach (var experience in _experienceNames)
        {
            TimeSpan time = _statistics.GetPlaytime(experience.Key);
            var line = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.Children.Add(new TextBlock { Text = experience.Value, FontSize = 11, Foreground = Brush("#C7D2DC") });
            var value = new TextBlock
            {
                Text = PlayerStatisticsService.Format(time), FontSize = 11,
                FontWeight = FontWeights.SemiBold, Foreground = Brush("#F2F5F8")
            };
            Grid.SetColumn(value, 1);
            line.Children.Add(value);
            details.Children.Add(line);
        }

        Content = root;
        BuildAvatar();
        Loaded += async (_, _) => await LoadOnlineSkinAsync(forceRefresh: true);
        Closed += (_, _) =>
        {
            _skinLoadCancellation.Cancel();
            _skinHttpClient.Dispose();
        };
    }

    private static SolidColorBrush Brush(string color) =>
        new((Color)ColorConverter.ConvertFromString(color));

    private void Viewer_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragging = true;
        _dragOrigin = e.GetPosition(_viewport);
        _viewport.CaptureMouse();
    }

    private void Viewer_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _dragging = false;
        _viewport.ReleaseMouseCapture();
    }

    private void Viewer_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging)
            return;
        Point current = e.GetPosition(_viewport);
        _dragAngle += (current.X - _dragOrigin.X) * 0.8;
        _dragOrigin = current;
        _rotation.Angle = _dragAngle;
    }

    private void ChangeSkin_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Elegir skin de Minecraft",
            Filter = "Imagen PNG (*.png)|*.png",
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            BitmapImage bitmap = LoadBitmap(dialog.FileName);
            if (bitmap.PixelWidth != 64 || bitmap.PixelHeight is not (64 or 32))
            {
                MessageBox.Show(this, "La skin debe ser PNG de 64×64 o 64×32 píxeles.",
                    "Skin no compatible", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EternalCraftLauncher", "profile");
            Directory.CreateDirectory(folder);
            string destination = Path.Combine(folder, "player-skin.png");
            File.Copy(dialog.FileName, destination, overwrite: true);
            _skin = bitmap;
            BuildAvatar();
            _skinStatus.Text = "Skin cargada desde " + Path.GetFileName(dialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            MessageBox.Show(this, "No se pudo cargar esa skin. Comprueba que sea un PNG válido.",
                "Error al cargar skin", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task LoadOnlineSkinAsync(bool forceRefresh = false)
    {
        if (_session is null || string.IsNullOrWhiteSpace(_session.AccessToken))
        {
            _skinStatus.Text = "Conecta una cuenta Microsoft con Minecraft Java para ver y cambiar tu skin oficial.";
            return;
        }

        if (_skin is not null && !forceRefresh)
            return;

        try
        {
            _skinStatus.Text = "Consultando la skin de tu cuenta…";
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.minecraftservices.com/minecraft/profile");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);
            using var response = await _skinHttpClient.SendAsync(request, _skinLoadCancellation.Token);
            response.EnsureSuccessStatusCode();
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(_skinLoadCancellation.Token));
            if (!document.RootElement.TryGetProperty("skins", out var skins) ||
                skins.ValueKind != JsonValueKind.Array || skins.GetArrayLength() == 0)
            {
                _skin = null;
                BuildAvatar();
                _skinStatus.Text = "Esta cuenta todavía no tiene una skin configurada.";
                return;
            }

            string? skinUrl = skins[0].TryGetProperty("url", out var urlElement) ? urlElement.GetString() : null;
            if (string.IsNullOrWhiteSpace(skinUrl))
                throw new InvalidDataException("La cuenta no devolvió una dirección de skin válida.");

            byte[] bytes = await _skinHttpClient.GetByteArrayAsync(skinUrl, _skinLoadCancellation.Token);
            using var stream = new MemoryStream(bytes);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            if (bitmap.PixelWidth != 64 || bitmap.PixelHeight is not (64 or 32) || !IsVisible)
                return;

            _skin = bitmap;
            BuildAvatar();
            _skinStatus.Text = "Skin oficial de tu cuenta cargada.";
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or IOException or NotSupportedException or ObjectDisposedException or JsonException or InvalidDataException)
        {
            if (exception is not OperationCanceledException)
                _skinStatus.Text = "No se pudo consultar la skin. Comprueba tu conexión o vuelve a iniciar sesión.";
        }
    }

    private async void ChangeSkin_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null || string.IsNullOrWhiteSpace(_session.AccessToken))
        {
            MessageBox.Show(this, "Primero conecta una cuenta Microsoft que tenga Minecraft Java.",
                "Cuenta necesaria", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new OpenFileDialog
        {
            Title = "Elegir nueva skin de Minecraft",
            Filter = "Imagen PNG (*.png)|*.png",
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            BitmapImage bitmap = LoadBitmap(dialog.FileName);
            if (bitmap.PixelWidth != 64 || bitmap.PixelHeight is not (64 or 32))
            {
                MessageBox.Show(this, "La skin debe ser PNG de 64×64 o 64×32 píxeles.",
                    "Skin no compatible", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            using var content = new MultipartFormDataContent();
            content.Add(new StringContent("classic"), "variant");
            var imageContent = new ByteArrayContent(await File.ReadAllBytesAsync(dialog.FileName));
            imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
            content.Add(imageContent, "file", Path.GetFileName(dialog.FileName));

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.minecraftservices.com/minecraft/profile/skins")
            {
                Content = content
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);
            _skinStatus.Text = "Subiendo la skin a tu cuenta…";
            using var response = await _skinHttpClient.SendAsync(request, _skinLoadCancellation.Token);
            if (!response.IsSuccessStatusCode)
            {
                string details = await response.Content.ReadAsStringAsync(_skinLoadCancellation.Token);
                throw new HttpRequestException($"Minecraft rechazó la skin ({(int)response.StatusCode}). {details}");
            }

            _skin = null;
            await LoadOnlineSkinAsync(forceRefresh: true);
            MessageBox.Show(this, "La skin se actualizó en tu cuenta de Minecraft.",
                "Skin actualizada", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or IOException or NotSupportedException)
        {
            _skinStatus.Text = "No se pudo actualizar la skin.";
            MessageBox.Show(this, "Minecraft no pudo actualizar la skin. Comprueba el formato y vuelve a intentarlo.",
                "Error al actualizar", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BuildAvatar()
    {
        _avatar.Children.Clear();
        Color head = Sample(8, 8, Color.FromRgb(190, 145, 110));
        Color hair = Sample(8, 0, Color.FromRgb(65, 45, 35));
        Color torso = Sample(20, 20, Color.FromRgb(50, 85, 125));
        Color arm = Sample(44, 20, _skin is null ? head : torso);
        Color leg = Sample(4, 20, Color.FromRgb(45, 55, 70));
        AddBox(0, 2.05, 0, 0.52, 0.52, 0.52, head);
        AddBox(0, 2.34, -0.01, 0.53, 0.12, 0.53, hair);
        AddBox(0, 1.38, 0, 0.52, 0.76, 0.28, torso);
        AddBox(-0.40, 1.39, 0, 0.23, 0.74, 0.25, arm);
        AddBox(0.40, 1.39, 0, 0.23, 0.74, 0.25, arm);
        AddBox(-0.14, 0.55, 0, 0.25, 0.82, 0.27, leg);
        AddBox(0.14, 0.55, 0, 0.25, 0.82, 0.27, leg);

        if (_skin is null)
        {
            Color eye = Color.FromRgb(38, 43, 52);
            AddBox(-0.12, 2.08, 0.265, 0.055, 0.055, 0.012, eye);
            AddBox(0.12, 2.08, 0.265, 0.055, 0.055, 0.012, eye);
            AddBox(0, 1.94, 0.265, 0.09, 0.025, 0.012, Color.FromRgb(105, 62, 54));
        }

        if (_skin is not null)
        {
            AddTexturedFrontFace(0, 2.05, 0.262, 0.52, 0.52, new Rect(8, 8, 8, 8));
            AddTexturedFrontFace(0, 1.38, 0.142, 0.52, 0.76, new Rect(20, 20, 8, 12));
            AddTexturedFrontFace(-0.40, 1.39, 0.127, 0.23, 0.74, new Rect(44, 20, 4, 12));
            AddTexturedFrontFace(0.40, 1.39, 0.127, 0.23, 0.74, new Rect(36, _skin.PixelHeight == 32 ? 20 : 52, 4, 12));
            AddTexturedFrontFace(-0.14, 0.55, 0.137, 0.25, 0.82, new Rect(4, 20, 4, 12));
            AddTexturedFrontFace(0.14, 0.55, 0.137, 0.25, 0.82, new Rect(20, _skin.PixelHeight == 32 ? 20 : 52, 4, 12));
        }
    }

    private void AddTexturedFrontFace(double x, double y, double z, double width, double height, Rect skinRegion)
    {
        if (_skin is null)
            return;
        double x0 = x - width / 2, x1 = x + width / 2;
        double y0 = y - height / 2, y1 = y + height / 2;
        var mesh = new MeshGeometry3D
        {
            Positions = new Point3DCollection
            {
                new(x0, y0, z), new(x1, y0, z), new(x1, y1, z), new(x0, y1, z)
            },
            TextureCoordinates = new PointCollection
            {
                new(0, 1), new(1, 1), new(1, 0), new(0, 0)
            },
            TriangleIndices = new Int32Collection { 0, 1, 2, 0, 2, 3 }
        };
        var brush = new ImageBrush(_skin)
        {
            Viewbox = new Rect(
                skinRegion.X / 64d,
                skinRegion.Y / _skin.PixelHeight,
                skinRegion.Width / 64d,
                skinRegion.Height / _skin.PixelHeight),
            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
            Stretch = Stretch.Fill
        };
        var material = new DiffuseMaterial(brush);
        _avatar.Children.Add(new GeometryModel3D(mesh, material) { BackMaterial = material });
    }

    private Color Sample(int x, int y, Color fallback)
    {
        if (_skin is null || x >= _skin.PixelWidth || y >= _skin.PixelHeight)
            return fallback;
        var pixels = new byte[4];
        var format = new FormatConvertedBitmap(_skin, PixelFormats.Bgra32, null, 0);
        format.CopyPixels(new Int32Rect(x, y, 1, 1), pixels, 4, 0);
        return Color.FromArgb(pixels[3], pixels[2], pixels[1], pixels[0]);
    }

    private void AddBox(double x, double y, double z, double width, double height, double depth, Color color)
    {
        double x0 = x - width / 2, x1 = x + width / 2;
        double y0 = y - height / 2, y1 = y + height / 2;
        double z0 = z - depth / 2, z1 = z + depth / 2;
        var mesh = new MeshGeometry3D
        {
            Positions = new Point3DCollection
            {
                new(x0,y0,z1), new(x1,y0,z1), new(x1,y1,z1), new(x0,y1,z1),
                new(x1,y0,z0), new(x0,y0,z0), new(x0,y1,z0), new(x1,y1,z0),
                new(x0,y0,z0), new(x0,y0,z1), new(x0,y1,z1), new(x0,y1,z0),
                new(x1,y0,z1), new(x1,y0,z0), new(x1,y1,z0), new(x1,y1,z1),
                new(x0,y1,z1), new(x1,y1,z1), new(x1,y1,z0), new(x0,y1,z0),
                new(x0,y0,z0), new(x1,y0,z0), new(x1,y0,z1), new(x0,y0,z1)
            },
            TriangleIndices = new Int32Collection
            {
                0,1,2, 0,2,3, 4,5,6, 4,6,7, 8,9,10, 8,10,11,
                12,13,14, 12,14,15, 16,17,18, 16,18,19, 20,21,22, 20,22,23
            }
        };
        var material = new DiffuseMaterial(new SolidColorBrush(color));
        _avatar.Children.Add(new GeometryModel3D(mesh, material) { BackMaterial = material });
    }
}
