using System;
using System.Drawing;
using System.Windows.Forms;
using PropertyManagement.Business;
using PropertyManagement.Helpers;
using PropertyManagement.UserControlsForms;
using PropertyManagement.UserControlsForms.Clients;
using PropertyManagement.UserControlsForms.Owners;
using PropertyManagement.UserControlsForms.Payments;
using PropertyManagement.UserControlsForms.Properties;
using PropertyManagement.UserControlsForms.Property_;
using PropertyManagement.UserControlsForms.RentalContracts;
using PropertyManagement.UserControlsForms.SaleContracts;
using PropertyManagement.UserControlsForms.Users;

namespace PropertyManagement
{
    public partial class frmMain : Form
    {
        private static class UiHelper
        {
            //to repair multi menus
            public static void ClearSelections(params AntdUI.Menu[] menus)
            {
                foreach (var menu in menus)
                {
                    foreach (AntdUI.MenuItem menuItem in menu.Items)
                    {
                        menuItem.Select = false;
                    }

                    menu.Invalidate();
                }
            }

            public static void LoadPage(
                UserControl userControl,
                AntdUI.In.Panel mainPanel,
                AntdUI.Breadcrumb pagePath
            )
            {
                mainPanel.SuspendLayout();

                mainPanel.Controls.Clear();

                if (userControl is IRefreshable)
                {
                    ((IRefreshable)userControl).RefreshData();
                }

                userControl.Dock = DockStyle.Fill;
                mainPanel.Controls.Add(userControl);
                userControl.BringToFront();

                mainPanel.ResumeLayout();

                AntdUI.BreadcrumbItem breadcrumbItem = new AntdUI.BreadcrumbItem();
                breadcrumbItem.Text = userControl.Name.ToString().Substring(2);
                pagePath.Items.Add(breadcrumbItem);
            }
        }

        //to make sure all pages loaded.
        private readonly ucDashboard _dashboard = new ucDashboard();
        private readonly ucProperties _properties = new ucProperties();
        private readonly ucOwners _owners = new ucOwners();
        private readonly ucClients _clients = new ucClients();
        private readonly ucRentalContracts _rentalContracts = new ucRentalContracts();
        private readonly ucSaleContracts _saleContracts = new ucSaleContracts();
        private readonly ucRentalPayments _payments = new ucRentalPayments();
        private readonly ucUsers _users = new ucUsers();
        private readonly ucAbout _About = new ucAbout();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            menu3.Items[0].Text = Global.username;
            menu1.SelectIndex(0);
            RegisterChildPageEvents();
        }

        private void RegisterChildPageEvents()
        { // |-----------------------|
            // | Properties            |
            // |-----------------------|

            _properties.ShowPropertyCardRequested += (
                object sender,
                ucProperties.PropertyIdEventArgs propertyEventArgs
            ) =>
            {
                ucPropertyShowInfo propertyPage = new ucPropertyShowInfo(propertyEventArgs);

                // =========================
                // Show Units
                // =========================

                propertyPage.ShowUnitsRequested += (s, args) =>
                {
                    ucUnits unitsPage = new ucUnits(args.PropertyID, args.UnitType);

                    // =========================
                    // Back To Property
                    // =========================

                    unitsPage.BackToPropertyRequested += (sender2, e2) =>
                    {
                        propertyPage.LoadPropertyInformation();

                        pnlMain.Controls.Clear();

                        propertyPage.Dock = DockStyle.Fill;

                        pnlMain.Controls.Add(propertyPage);

                        propertyPage.BringToFront();

                        if (PagesPath.Items.Count > 0)
                        {
                            PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                        }
                    };

                    // =========================
                    // View Unit
                    // =========================

                    unitsPage.ShowUnitRequested += (sender2, unitArgs) =>
                    {
                        if (unitArgs.UnitType == ucUnits.enUnitType.Residential)
                        {
                            ucResidentialUnitShowInfo showPage = new ucResidentialUnitShowInfo(
                                unitArgs.UnitID
                            );

                            showPage.BackToUnitsRequested += (sender3, e3) =>
                            {
                                unitsPage.RefreshData();

                                pnlMain.Controls.Clear();

                                unitsPage.Dock = DockStyle.Fill;

                                pnlMain.Controls.Add(unitsPage);

                                unitsPage.BringToFront();

                                if (PagesPath.Items.Count > 0)
                                {
                                    PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                                }
                            };

                            UiHelper.LoadPage(showPage, pnlMain, PagesPath);
                        }
                        else
                        {
                            ucCommercialUnitShowInfo showPage = new ucCommercialUnitShowInfo(
                                unitArgs.UnitID
                            );

                            showPage.BackToUnitsRequested += (sender3, e3) =>
                            {
                                unitsPage.RefreshData();

                                pnlMain.Controls.Clear();

                                unitsPage.Dock = DockStyle.Fill;

                                pnlMain.Controls.Add(unitsPage);

                                unitsPage.BringToFront();

                                if (PagesPath.Items.Count > 0)
                                {
                                    PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                                }
                            };

                            UiHelper.LoadPage(showPage, pnlMain, PagesPath);
                        }
                    };

                    // =========================
                    // Edit Unit
                    // =========================

                    unitsPage.EditUnitRequested += (sender2, unitArgs) =>
                    {
                        if (unitArgs.UnitType == ucUnits.enUnitType.Residential)
                        {
                            ucResidentialUnitAddEdit editPage = new ucResidentialUnitAddEdit(
                                args.PropertyID,
                                unitArgs.UnitID
                            );

                            editPage.BackToPropertyRequested += (sender3, e3) =>
                            {
                                unitsPage.RefreshData();

                                pnlMain.Controls.Clear();

                                unitsPage.Dock = DockStyle.Fill;

                                pnlMain.Controls.Add(unitsPage);

                                unitsPage.BringToFront();

                                if (PagesPath.Items.Count > 0)
                                {
                                    PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                                }
                            };

                            UiHelper.LoadPage(editPage, pnlMain, PagesPath);
                        }
                        else
                        {
                            ucCommercialUnitAddEdit editPage = new ucCommercialUnitAddEdit(
                                args.PropertyID,
                                unitArgs.UnitID
                            );

                            editPage.BackToPropertyRequested += (sender3, e3) =>
                            {
                                unitsPage.RefreshData();

                                pnlMain.Controls.Clear();

                                unitsPage.Dock = DockStyle.Fill;

                                pnlMain.Controls.Add(unitsPage);

                                unitsPage.BringToFront();

                                if (PagesPath.Items.Count > 0)
                                {
                                    PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                                }
                            };

                            UiHelper.LoadPage(editPage, pnlMain, PagesPath);
                        }
                    };
                    // =========================
                    // Load Units Page
                    // =========================

                    UiHelper.LoadPage(unitsPage, pnlMain, PagesPath);
                };

                // =========================
                // Add Residential Unit
                // =========================

                propertyPage.AddResidentialUnitRequested += propertyID =>
                {
                    ucResidentialUnitAddEdit addPage = new ucResidentialUnitAddEdit(propertyID);

                    addPage.BackToPropertyRequested += (sender2, e2) =>
                    {
                        propertyPage.LoadPropertyInformation();

                        pnlMain.Controls.Clear();

                        propertyPage.Dock = DockStyle.Fill;

                        pnlMain.Controls.Add(propertyPage);

                        propertyPage.BringToFront();

                        if (PagesPath.Items.Count > 0)
                        {
                            PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                        }
                    };

                    UiHelper.LoadPage(addPage, pnlMain, PagesPath);
                };

                // =========================
                // Add Commercial Unit
                // =========================

                propertyPage.AddCommercialUnitRequested += propertyID =>
                {
                    ucCommercialUnitAddEdit addPage = new ucCommercialUnitAddEdit(propertyID);

                    addPage.BackToPropertyRequested += (sender2, e2) =>
                    {
                        propertyPage.LoadPropertyInformation();

                        pnlMain.Controls.Clear();

                        propertyPage.Dock = DockStyle.Fill;

                        pnlMain.Controls.Add(propertyPage);

                        propertyPage.BringToFront();

                        if (PagesPath.Items.Count > 0)
                        {
                            PagesPath.Items.RemoveAt(PagesPath.Items.Count - 1);
                        }
                    };

                    UiHelper.LoadPage(addPage, pnlMain, PagesPath);
                };

                // =========================
                // Load Property Page
                // =========================

                UiHelper.LoadPage(propertyPage, pnlMain, PagesPath);
            };

            _properties.AddEditPropertyRequested += (sender, e) =>
            {
                ucPropertiesAddEdit page = new ucPropertiesAddEdit(e);

                page.BackToPropertiesRequested += (s, args) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_properties, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(page, pnlMain, PagesPath);
            };

            // |-------------------|
            // | Owners {Beginning}|
            // |-------------------|

            _owners.AddEditOwnerRequested += (
                object sender,
                ucOwners.OwnerEventArgs ownerEventArgs
            ) =>
            {
                var addEditPage = new ucOwnersAddEdit(ownerEventArgs);

                addEditPage.BackToOwnersRequested += (s, args) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_owners, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(addEditPage, pnlMain, PagesPath);
            };

            _owners.ShowOwnerCardRequested += (
                object sender,
                ucOwners.OwnerIdEventArgs ownerEventArgs
            ) =>
            {
                UiHelper.LoadPage(new ucOwnerShowInfo(ownerEventArgs), pnlMain, PagesPath);
            };

            // |-------------------|
            // |   Owners {End}    |
            // |-------------------|

            // |-------------------|
            // |Clients {Beginning}|
            // |-------------------|

            _clients.ShowClientCardRequested += (
                object sender,
                ucClients.ClientIdEventArgs clientEventArgs
            ) =>
            {
                UiHelper.LoadPage(new ucClientShowInfo(clientEventArgs), pnlMain, PagesPath);
            };

            _clients.AddEditClientRequested += (
                object sender,
                ucClients.ClientEventArgs clientEventArgs
            ) =>
            {
                var addEditPage = new ucClientsAddEdit(clientEventArgs);

                addEditPage.BackToClientsRequested += (s, args) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_clients, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(addEditPage, pnlMain, PagesPath);
            };

            // |-------------------|
            // | Clients {End}     |
            // |-------------------|

            // |-------------------|
            // | Users {Beginning} |
            // |-------------------|
            _users.ShowUserCardRequested += (
                object sender,
                ucUsers.UserIdEventArgs userEventArgs
            ) =>
            {
                UiHelper.LoadPage(new ucUserShowInfo(userEventArgs), pnlMain, PagesPath);
            };

            _users.AddEditUserRequested += (object sender, ucUsers.UserEventArgs userEventArgs) =>
            {
                var addEditPage = new ucUsersAddEdit(userEventArgs);

                addEditPage.BackToUsersRequested += (s, args) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_users, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(addEditPage, pnlMain, PagesPath);
            };
            // |-------------------|
            // | Users {End}       |
            // |-------------------|

            // |--------------------------------|
            // | Rental Contracts {Beginning}   |
            // |--------------------------------|

            _rentalContracts.AddRentalContractRequested += (sender, args) =>
            {
                var addPage = new ucRentalContractsAddEdit();

                addPage.BackToRentalContractsRequested += (s, e) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_rentalContracts, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(addPage, pnlMain, PagesPath);
            };

            _rentalContracts.EditRentalContractRequested += (sender, args) =>
            {
                var editPage = new ucRentalContractsAddEdit(args.RentalContractID);

                editPage.BackToRentalContractsRequested += (s, e) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_rentalContracts, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(editPage, pnlMain, PagesPath);
            };

            _rentalContracts.ShowRentalContractRequested += (sender, args) =>
            {
                UiHelper.LoadPage(new ucRentalContractShowInfo(args), pnlMain, PagesPath);
            };

            // |--------------------------------|
            // | Rental Contracts {End}         |
            // |--------------------------------|

            // |------------------------|
            // | Sale Contracts {Begin} |
            // |------------------------|

            _saleContracts.AddSaleContractRequested += (sender, args) =>
            {
                var addPage = new ucSaleContractsAddEdit();

                addPage.BackToSaleContractsRequested += (s, e) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_saleContracts, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(addPage, pnlMain, PagesPath);
            };

            _saleContracts.EditSaleContractRequested += (sender, args) =>
            {
                var editPage = new ucSaleContractsAddEdit(args.SaleContractID);

                editPage.BackToSaleContractsRequested += (s, e) =>
                {
                    ResetPagePath();

                    UiHelper.LoadPage(_saleContracts, pnlMain, PagesPath);
                };

                UiHelper.LoadPage(editPage, pnlMain, PagesPath);
            };

            _saleContracts.ShowSaleContractRequested += (sender, args) =>
            {
                UiHelper.LoadPage(new ucSaleContractShowInfo(args), pnlMain, PagesPath);
            };

            // |------------------------|
            // | Sale Contracts {End}   |
            // |------------------------|
        }

        private void ResetPagePath()
        {
            if (PagesPath.Items.Count >= 1)
            {
                PagesPath.Items.Clear();
            }
        }

        private void menu1_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            UserLogic currentUser = UserLogic.Find(Global.currentUserID);

            if (currentUser == null)
            {
                MessageBox.Show(
                    "You can't use the system without signed user.",
                    "SYSTEM DENIED!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (currentUser.isActive != true)
            {
                MessageBox.Show(
                    "your user is inactive!.",
                    "inactive user.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            UiHelper.ClearSelections(menu2, menu3); // fix multi menus problem.

            AntdUI.MenuItem selectedMenuItem = menu1.GetSelectItem();

            ResetPagePath();

            switch (selectedMenuItem.ID)
            {
                case "menuDashboard":

                    UiHelper.LoadPage(_dashboard, pnlMain, PagesPath);
                    break;

                case "menuProperties":
                    UiHelper.LoadPage(_properties, pnlMain, PagesPath);
                    break;

                case "menuOwners":
                    UiHelper.LoadPage(_owners, pnlMain, PagesPath);
                    break;

                case "menuClients":
                    UiHelper.LoadPage(_clients, pnlMain, PagesPath);
                    break;

                case "menuRentalContracts":
                    UiHelper.LoadPage(_rentalContracts, pnlMain, PagesPath);
                    break;

                case "menuSaleContracts":
                    UiHelper.LoadPage(_saleContracts, pnlMain, PagesPath);
                    break;

                case "menuPayments":
                    UiHelper.LoadPage(_payments, pnlMain, PagesPath);
                    break;

                case "menuUsers":

                    if (currentUser == null || currentUser.RoleID != 1)
                    {
                        MessageBox.Show(
                            "You don't have permission to access this page.",
                            "Access Denied",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }

                    UiHelper.LoadPage(_users, pnlMain, PagesPath);
                    break;
            }
        }

        private void menu2_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            UiHelper.ClearSelections(menu1, menu3); // fix multi menus problem.
            pnlMain.Controls.Clear();

            UiHelper.LoadPage(_About, pnlMain, PagesPath);
        }

        private bool _isLoggingOut;

        private void menu3_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            using (Font modalFont = new Font("Segoe UI", 10F))
            {
                var config = new AntdUI.Modal.Config(
                    this,
                    "Session Options",
                    "What would you like to do?",
                    AntdUI.TType.Warn
                )
                {
                    Font = modalFont,

                    CancelText = null,

                    OkText = "Cancel",
                    OkType = AntdUI.TTypeMini.Default,

                    Btns = new AntdUI.Modal.Btn[]
                    {
                        new AntdUI.Modal.Btn("logout", "Logout", AntdUI.TTypeMini.Primary)
                        {
                            DialogResult = DialogResult.Retry,
                        },
                        new AntdUI.Modal.Btn("exit", "Exit Application", AntdUI.TTypeMini.Error)
                        {
                            DialogResult = DialogResult.Abort,
                        },
                    },
                };

                DialogResult result = AntdUI.Modal.open(config);

                if (result == DialogResult.Retry)
                {
                    _isLoggingOut = true;

                    Global.currentUserID = -1;
                    Global.username = string.Empty;

                    Global.CurrentLoginForm.Show();

                    this.Close();
                }
                else if (result == DialogResult.Abort)
                {
                    _isLoggingOut = false;
                    this.Close();
                }
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
            {
                Application.Exit();
            }
        }
    }
}
