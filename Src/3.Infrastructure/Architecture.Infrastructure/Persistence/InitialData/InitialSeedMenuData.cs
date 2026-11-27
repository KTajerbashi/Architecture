using Architecture.Domain.Aggregates.Setting;
using Architecture.Domain.Parameters;
using Architecture.SharedKernel.Enums;

namespace Architecture.Infrastructure.Persistence.InitialData;

public static class InitialSeedMenuData
{
    private static int OrderCount { get; set; } = 1;
    public static MenuEntity CreateBaseInfo()
    {
        int orderCount = 1;
        var aggregate = CreateRoot(
            title: "تعاریف پایه",
            titleEn: "BaseInfo",
            icon: "base",
            path: string.Empty,
            menuType: MenuLevelEnum.Sub);

        aggregate.AddChild(CreateChildParameter(
            title: "اشخاص",
            titleEn: "People",
            icon: "/assets/images/menuicons/01.People.png",
            path: "/basic/people",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));

        aggregate.AddChild(CreateChildParameter(
            title: "تناژ استاندارد",
            titleEn: "StandardTonnage",
            icon: "/assets/images/menuicons/02.StandardTonnage.png",
            path: "/basic/standard-tonnage",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));

        aggregate.AddChild(CreateChildParameter(
            title: "آیتم های نرخنامه",
            titleEn: "LetterRateItems",
            icon: "/assets/images/menuicons/03.LetterRateItems.png",
            path: "/basic/letter-rate-items",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تناژ زباله قابل قبول",
            titleEn: "AcceptableWasteTonnage",
            icon: "/assets/images/menuicons/04.AcceptableWasteTonnage.png",
            path: "/basic/acceptable-waste-tonnage",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تعریف خودرو حمل پسماند",
            titleEn: "WasteTransportVehicle",
            icon: "/assets/images/menuicons/05.WasteTransportVehicle.png",
            path: "/basic/waste-transport-vehicle",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تعریف باسکول",
            titleEn: "BascoleDefinition",
            icon: "/assets/images/menuicons/06.BascoleDefinition.png",
            path: "/basic/bascole-definition",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "گروه بندی انواع زباله",
            titleEn: "GroupingWasteTypes",
            icon: "/assets/images/menuicons/07.GroupingWasteTypes.png",
            path: "/basic/grouping-waste-types",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "انواع زباله",
            titleEn: "TypesOfWaste",
            icon: "/assets/images/menuicons/08.TypesOfWaste.png",
            path: "/basic/types-of-waste",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "انواع کارفرما",
            titleEn: "TypesOfEmployers",
            icon: "/assets/images/menuicons/09.TypesOfEmployers.png",
            path: "/basic/types-of-employers",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تعریف کارفرما",
            titleEn: "DefineOfEmployers",
            icon: "/assets/images/menuicons/10.DefineOfEmployers.png",
            path: "/basic/define-of-employers",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "انواع پیمانکار/حمل کننده بار",
            titleEn: "TypesOfContractorsCarriers",
            icon: "/assets/images/menuicons/11.TypesOfContractorsCarriers.png",
            path: "/basic/types-of-contractors-carriers",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تعریف پیمانکار/حمل کننده بار",
            titleEn: "DefineOfContractorsCarriers",
            icon: "/assets/images/menuicons/12.DefineOfContractorsCarriers.png",
            path: "/basic/define-of-contractors-carriers",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));

        aggregate.AddChild(CreateChildParameter(
            title: "محل های پذیرش و تخلیه زباله",
            titleEn: "WasteCollectionDisposalTransport",
            icon: "/assets/images/menuicons/13.WasteCollectionDisposalTransport.png",
            path: "/basic/waste-collection-disposal-transport",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));

        return aggregate;
    }
    public static MenuEntity CreateSecurity()
    {
        int orderCount = 1;
        var aggregate = CreateRoot(
            title: "مدیریت امنیت",
            titleEn: "Security",
            icon: "lock",
            path: string.Empty,
            menuType: MenuLevelEnum.Sub);

        aggregate.AddChild(CreateChildParameter(
            title: "منوها",
            titleEn: "MenuManagement",
            icon: "/assets/images/menuicons/01.MenuManagement.png",
            path: "/security/menu-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "کاربران",
            titleEn: "UserManagement",
            icon: "/assets/images/menuicons/02.UserManagement.png",
            path: "/security/user-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "نقش ها",
            titleEn: "RoleManagement",
            icon: "/assets/images/menuicons/03.RoleManagement.png",
            path: "/security/role-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "گروه کاربری",
            titleEn: "GroupManagement",
            icon: "/assets/images/menuicons/04.GroupManagement.png",
            path: "/security/group-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "چارت سازمانی",
            titleEn: "OrganizationChart",
            icon: "/assets/images/menuicons/05.OrganizationChart.png",
            path: "/security/organization-chart",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "مدیریت دسترسی",
            titleEn: "PrivilegeManagement",
            icon: "/assets/images/menuicons/06.PrivilegeManagement.png",
            path: "/security/privilege-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "تنظمیات پایه",
            titleEn: "SettingManagement",
            icon: "/assets/images/menuicons/07.SettingManagement.png",
            path: "/security/setting-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));
        aggregate.AddChild(CreateChildParameter(
            title: "مانیتورینگ",
            titleEn: "LogMonitory",
            icon: "/assets/images/menuicons/08.LogMonitory.png",
            path: "/security/log-monitory",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
            ));

        return aggregate;
    }
    public static MenuEntity CreateWorkflow()
    {
        int orderCount = 1;

        var aggregate = CreateRoot(
            title: "مدیریت فرآیند",
            titleEn: "WorkflowManagement",
            icon: "workflow",
            path: string.Empty,
            menuType: MenuLevelEnum.Sub);

        aggregate.AddChild(CreateChildParameter(
            title: "مدیریت فرم‌ها",
            titleEn: "WorkflowForms",
            icon: "/assets/images/menuicons/01.WorkflowForms.png",
            path: "/workflow/workflow-forms",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "مدیریت فرآیندها",
            titleEn: "WorkflowManagement",
            icon: "/assets/images/menuicons/02.WorkflowManagement.png",
            path: "/workflow/workflow-management",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "شروع فرآیند",
            titleEn: "WorkflowStart",
            icon: "/assets/images/menuicons/03.WorkflowStart.png",
            path: "/workflow/workflow-start",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "کارتابل فرآیندها",
            titleEn: "WorkflowCartable",
            icon: "/assets/images/menuicons/04.WorkflowCartable.png",
            path: "/workflow/workflow-cartable",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "پیگیری فرآیند",
            titleEn: "WorkflowTracking",
            icon: "/assets/images/menuicons/05.WorkflowTracking.png",
            path: "/workflow/workflow-tracking",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "بایگانی فرآیندها",
            titleEn: "WorkflowArchive",
            icon: "/assets/images/menuicons/06.WorkflowArchive.png",
            path: "/workflow/workflow-archive",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "پایگاه فرآیند",
            titleEn: "WorkflowRepository",
            icon: "/assets/images/menuicons/07.WorkflowRepository.png",
            path: "/workflow/workflow-repository",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        aggregate.AddChild(CreateChildParameter(
            title: "مانیتورینگ",
            titleEn: "WorkflowMonitoring",
            icon: "/assets/images/menuicons/08.WorkflowMonitoring.png",
            path: "/workflow/workflow-monitoring",
            orderNo: orderCount++,
            menuType: MenuLevelEnum.Link
        ));

        return aggregate;
    }
    public static List<MenuEntity> InitialMenus()
    {
        var menus = new List<MenuEntity>();

        var dashboard = CreateRoot(
            title: "داشبورد",
            titleEn: "Dashboard",
            icon: "home",
            path: "/dashboard/default",
            menuType: MenuLevelEnum.Link);

        var ecommerce = CreateRoot(
            title: "تجاری",
            titleEn: "Ecommerce",
            icon: "ecommerce",
            path: "/dashboard/ecommerce",
            menuType: MenuLevelEnum.Link);

        menus.Add(dashboard);

        menus.Add(ecommerce);

        menus.Add(CreateSecurity());

        //menus.Add(CreateBaseInfo());

        //menus.Add(CreateWorkflow());

        return menus;
    }

    #region Factory

    private static MenuEntity CreateRoot(
        string title,
        string titleEn,
        string icon,
        string path,
        MenuLevelEnum menuType)
    {
        return MenuEntity.Create(
            new MenuParameter.Create(
                title,
                titleEn,
                icon,
                path,
                null,
                OrderCount++,
                menuType
                ));
    }

    private static MenuParameter.Create CreateChildParameter(
        string title,
        string titleEn,
        string icon,
        string path,
        int orderNo,
        MenuLevelEnum menuType)
    {
        return new MenuParameter.Create(
            Title: title,
            TitleEn: titleEn,
            Icon: icon,
            Path: path,
            ParentId: null,
            OrderNo: orderNo,
            MenuType: menuType);
    }



    #endregion
}
