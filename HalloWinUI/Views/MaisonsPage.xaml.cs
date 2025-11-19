using HalloWinUI.Data;
using HalloWinUI.Models;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace HalloWinUI.Views
{

    public sealed partial class MaisonsPage : Page
    {
        public MainMaisonsViewModel ViewModel { get; }

        public MaisonsPage()
        {
            InitializeComponent();
            ViewModel = new MainMaisonsViewModel(new HalloweenDataProvider());
            root.Loaded += Root_Loaded;
        }

        private void Root_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.ChargerMaisons();
        }

        private async void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.MaisonSelectionnee == null)
            {
                return;
            }

            // Affichage d'une boîte de dialogue de confirmation de suppression
            ContentDialog dialog = new ContentDialog
            {
                Title = "Confirmer la suppression",
                Content = $"Êtes-vous sûr de vouloir supprimer la maison à l'adresse :\n{ViewModel.MaisonSelectionnee.Adresse}?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            dialog.XamlRoot = this.Content.XamlRoot;

            ContentDialogResult result = await dialog.ShowAsync();

            // Si l'utilisateur a cliqué sur le bouton "Supprimer"
            if (result == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerMaison();
            }
        }
        private  void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Ce n'est pas le rôle du code behind de manipuler les collections mais
            //      tu dois appeler une méthode du ViewModel qui elle ajouter l'élément.
            //      (Comme pour supprimer plus haut).
            // TODO: Pas d'utilisation de TXTAjouter.Text directement ici,
            //      va se faire via le binding s'il est fait correctement.
            ViewModel.Maisons.Add(new MaisonViewModel(new Maison(TXTAjouter.Text)));
            FlyoutAjouter.Hide();
        }
    }
}
