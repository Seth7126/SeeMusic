using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200028D RID: 653
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x0600330D RID: 13069 RVA: 0x00111134 File Offset: 0x0010F334
	[CallerCount(161)]
	[CachedScanResults(RefRangeStart = 244628, RefRangeEnd = 244789, XrefRangeStart = 244628, XrefRangeEnd = 244789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static uint ComputeStringHash(string s)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x0011118C File Offset: 0x0010F38C
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "", "<PrivateImplementationDetails>");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr);
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100670011);
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x000021EC File Offset: 0x000003EC
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700110B RID: 4363
	// (get) Token: 0x06003310 RID: 13072 RVA: 0x001114DC File Offset: 0x0010F6DC
	// (set) Token: 0x06003311 RID: 13073 RVA: 0x001114FA File Offset: 0x0010F6FA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68 0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5, (void*)(&value));
		}
	}

	// Token: 0x1700110C RID: 4364
	// (get) Token: 0x06003312 RID: 13074 RVA: 0x0011150C File Offset: 0x0010F70C
	// (set) Token: 0x06003313 RID: 13075 RVA: 0x0011152A File Offset: 0x0010F72A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D, (void*)(&value));
		}
	}

	// Token: 0x1700110D RID: 4365
	// (get) Token: 0x06003314 RID: 13076 RVA: 0x0011153C File Offset: 0x0010F73C
	// (set) Token: 0x06003315 RID: 13077 RVA: 0x0011155A File Offset: 0x0010F75A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960 21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82, (void*)(&value));
		}
	}

	// Token: 0x1700110E RID: 4366
	// (get) Token: 0x06003316 RID: 13078 RVA: 0x0011156C File Offset: 0x0010F76C
	// (set) Token: 0x06003317 RID: 13079 RVA: 0x0011158A File Offset: 0x0010F78A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6, (void*)(&value));
		}
	}

	// Token: 0x1700110F RID: 4367
	// (get) Token: 0x06003318 RID: 13080 RVA: 0x0011159C File Offset: 0x0010F79C
	// (set) Token: 0x06003319 RID: 13081 RVA: 0x001115BA File Offset: 0x0010F7BA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD, (void*)(&value));
		}
	}

	// Token: 0x17001110 RID: 4368
	// (get) Token: 0x0600331A RID: 13082 RVA: 0x001115CC File Offset: 0x0010F7CC
	// (set) Token: 0x0600331B RID: 13083 RVA: 0x001115EA File Offset: 0x0010F7EA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_112 28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_112 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02, (void*)(&value));
		}
	}

	// Token: 0x17001111 RID: 4369
	// (get) Token: 0x0600331C RID: 13084 RVA: 0x001115FC File Offset: 0x0010F7FC
	// (set) Token: 0x0600331D RID: 13085 RVA: 0x0011161A File Offset: 0x0010F81A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_1212 2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_1212 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122, (void*)(&value));
		}
	}

	// Token: 0x17001112 RID: 4370
	// (get) Token: 0x0600331E RID: 13086 RVA: 0x0011162C File Offset: 0x0010F82C
	// (set) Token: 0x0600331F RID: 13087 RVA: 0x0011164A File Offset: 0x0010F84A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123, (void*)(&value));
		}
	}

	// Token: 0x17001113 RID: 4371
	// (get) Token: 0x06003320 RID: 13088 RVA: 0x0011165C File Offset: 0x0010F85C
	// (set) Token: 0x06003321 RID: 13089 RVA: 0x0011167A File Offset: 0x0010F87A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882, (void*)(&value));
		}
	}

	// Token: 0x17001114 RID: 4372
	// (get) Token: 0x06003322 RID: 13090 RVA: 0x0011168C File Offset: 0x0010F88C
	// (set) Token: 0x06003323 RID: 13091 RVA: 0x001116AA File Offset: 0x0010F8AA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94, (void*)(&value));
		}
	}

	// Token: 0x17001115 RID: 4373
	// (get) Token: 0x06003324 RID: 13092 RVA: 0x001116BC File Offset: 0x0010F8BC
	// (set) Token: 0x06003325 RID: 13093 RVA: 0x001116DA File Offset: 0x0010F8DA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA, (void*)(&value));
		}
	}

	// Token: 0x17001116 RID: 4374
	// (get) Token: 0x06003326 RID: 13094 RVA: 0x001116EC File Offset: 0x0010F8EC
	// (set) Token: 0x06003327 RID: 13095 RVA: 0x0011170A File Offset: 0x0010F90A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179, (void*)(&value));
		}
	}

	// Token: 0x17001117 RID: 4375
	// (get) Token: 0x06003328 RID: 13096 RVA: 0x0011171C File Offset: 0x0010F91C
	// (set) Token: 0x06003329 RID: 13097 RVA: 0x0011173A File Offset: 0x0010F93A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6, (void*)(&value));
		}
	}

	// Token: 0x17001118 RID: 4376
	// (get) Token: 0x0600332A RID: 13098 RVA: 0x0011174C File Offset: 0x0010F94C
	// (set) Token: 0x0600332B RID: 13099 RVA: 0x0011176A File Offset: 0x0010F96A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_38 540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_38 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D, (void*)(&value));
		}
	}

	// Token: 0x17001119 RID: 4377
	// (get) Token: 0x0600332C RID: 13100 RVA: 0x0011177C File Offset: 0x0010F97C
	// (set) Token: 0x0600332D RID: 13101 RVA: 0x0011179A File Offset: 0x0010F99A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68 58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6, (void*)(&value));
		}
	}

	// Token: 0x1700111A RID: 4378
	// (get) Token: 0x0600332E RID: 13102 RVA: 0x001117AC File Offset: 0x0010F9AC
	// (set) Token: 0x0600332F RID: 13103 RVA: 0x001117CA File Offset: 0x0010F9CA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7, (void*)(&value));
		}
	}

	// Token: 0x1700111B RID: 4379
	// (get) Token: 0x06003330 RID: 13104 RVA: 0x001117DC File Offset: 0x0010F9DC
	// (set) Token: 0x06003331 RID: 13105 RVA: 0x001117FA File Offset: 0x0010F9FA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4, (void*)(&value));
		}
	}

	// Token: 0x1700111C RID: 4380
	// (get) Token: 0x06003332 RID: 13106 RVA: 0x0011180C File Offset: 0x0010FA0C
	// (set) Token: 0x06003333 RID: 13107 RVA: 0x0011182A File Offset: 0x0010FA2A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A, (void*)(&value));
		}
	}

	// Token: 0x1700111D RID: 4381
	// (get) Token: 0x06003334 RID: 13108 RVA: 0x0011183C File Offset: 0x0010FA3C
	// (set) Token: 0x06003335 RID: 13109 RVA: 0x0011185A File Offset: 0x0010FA5A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960 77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D, (void*)(&value));
		}
	}

	// Token: 0x1700111E RID: 4382
	// (get) Token: 0x06003336 RID: 13110 RVA: 0x0011186C File Offset: 0x0010FA6C
	// (set) Token: 0x06003337 RID: 13111 RVA: 0x0011188A File Offset: 0x0010FA8A
	public unsafe static long 8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D, (void*)(&value));
		}
	}

	// Token: 0x1700111F RID: 4383
	// (get) Token: 0x06003338 RID: 13112 RVA: 0x0011189C File Offset: 0x0010FA9C
	// (set) Token: 0x06003339 RID: 13113 RVA: 0x001118BA File Offset: 0x0010FABA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD, (void*)(&value));
		}
	}

	// Token: 0x17001120 RID: 4384
	// (get) Token: 0x0600333A RID: 13114 RVA: 0x001118CC File Offset: 0x0010FACC
	// (set) Token: 0x0600333B RID: 13115 RVA: 0x001118EA File Offset: 0x0010FAEA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B, (void*)(&value));
		}
	}

	// Token: 0x17001121 RID: 4385
	// (get) Token: 0x0600333C RID: 13116 RVA: 0x001118FC File Offset: 0x0010FAFC
	// (set) Token: 0x0600333D RID: 13117 RVA: 0x0011191A File Offset: 0x0010FB1A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F, (void*)(&value));
		}
	}

	// Token: 0x17001122 RID: 4386
	// (get) Token: 0x0600333E RID: 13118 RVA: 0x0011192C File Offset: 0x0010FB2C
	// (set) Token: 0x0600333F RID: 13119 RVA: 0x0011194A File Offset: 0x0010FB4A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC, (void*)(&value));
		}
	}

	// Token: 0x17001123 RID: 4387
	// (get) Token: 0x06003340 RID: 13120 RVA: 0x0011195C File Offset: 0x0010FB5C
	// (set) Token: 0x06003341 RID: 13121 RVA: 0x0011197A File Offset: 0x0010FB7A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919, (void*)(&value));
		}
	}

	// Token: 0x17001124 RID: 4388
	// (get) Token: 0x06003342 RID: 13122 RVA: 0x0011198C File Offset: 0x0010FB8C
	// (set) Token: 0x06003343 RID: 13123 RVA: 0x001119AA File Offset: 0x0010FBAA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44 B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E, (void*)(&value));
		}
	}

	// Token: 0x17001125 RID: 4389
	// (get) Token: 0x06003344 RID: 13124 RVA: 0x001119BC File Offset: 0x0010FBBC
	// (set) Token: 0x06003345 RID: 13125 RVA: 0x001119DA File Offset: 0x0010FBDA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41, (void*)(&value));
		}
	}

	// Token: 0x17001126 RID: 4390
	// (get) Token: 0x06003346 RID: 13126 RVA: 0x001119EC File Offset: 0x0010FBEC
	// (set) Token: 0x06003347 RID: 13127 RVA: 0x00111A0A File Offset: 0x0010FC0A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA, (void*)(&value));
		}
	}

	// Token: 0x17001127 RID: 4391
	// (get) Token: 0x06003348 RID: 13128 RVA: 0x00111A1C File Offset: 0x0010FC1C
	// (set) Token: 0x06003349 RID: 13129 RVA: 0x00111A3A File Offset: 0x0010FC3A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416 D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9, (void*)(&value));
		}
	}

	// Token: 0x17001128 RID: 4392
	// (get) Token: 0x0600334A RID: 13130 RVA: 0x00111A4C File Offset: 0x0010FC4C
	// (set) Token: 0x0600334B RID: 13131 RVA: 0x00111A6A File Offset: 0x0010FC6A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D, (void*)(&value));
		}
	}

	// Token: 0x17001129 RID: 4393
	// (get) Token: 0x0600334C RID: 13132 RVA: 0x00111A7C File Offset: 0x0010FC7C
	// (set) Token: 0x0600334D RID: 13133 RVA: 0x00111A9A File Offset: 0x0010FC9A
	public unsafe static long DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51, (void*)(&value));
		}
	}

	// Token: 0x1700112A RID: 4394
	// (get) Token: 0x0600334E RID: 13134 RVA: 0x00111AAC File Offset: 0x0010FCAC
	// (set) Token: 0x0600334F RID: 13135 RVA: 0x00111ACA File Offset: 0x0010FCCA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_56 DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_56 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7, (void*)(&value));
		}
	}

	// Token: 0x1700112B RID: 4395
	// (get) Token: 0x06003350 RID: 13136 RVA: 0x00111ADC File Offset: 0x0010FCDC
	// (set) Token: 0x06003351 RID: 13137 RVA: 0x00111AFA File Offset: 0x0010FCFA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416 DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660, (void*)(&value));
		}
	}

	// Token: 0x1700112C RID: 4396
	// (get) Token: 0x06003352 RID: 13138 RVA: 0x00111B0C File Offset: 0x0010FD0C
	// (set) Token: 0x06003353 RID: 13139 RVA: 0x00111B2A File Offset: 0x0010FD2A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D, (void*)(&value));
		}
	}

	// Token: 0x1700112D RID: 4397
	// (get) Token: 0x06003354 RID: 13140 RVA: 0x00111B3C File Offset: 0x0010FD3C
	// (set) Token: 0x06003355 RID: 13141 RVA: 0x00111B5A File Offset: 0x0010FD5A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_664 DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_664 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E, (void*)(&value));
		}
	}

	// Token: 0x1700112E RID: 4398
	// (get) Token: 0x06003356 RID: 13142 RVA: 0x00111B6C File Offset: 0x0010FD6C
	// (set) Token: 0x06003357 RID: 13143 RVA: 0x00111B8A File Offset: 0x0010FD8A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501, (void*)(&value));
		}
	}

	// Token: 0x1700112F RID: 4399
	// (get) Token: 0x06003358 RID: 13144 RVA: 0x00111B9C File Offset: 0x0010FD9C
	// (set) Token: 0x06003359 RID: 13145 RVA: 0x00111BBA File Offset: 0x0010FDBA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6, (void*)(&value));
		}
	}

	// Token: 0x17001130 RID: 4400
	// (get) Token: 0x0600335A RID: 13146 RVA: 0x00111BCC File Offset: 0x0010FDCC
	// (set) Token: 0x0600335B RID: 13147 RVA: 0x00111BEA File Offset: 0x0010FDEA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED, (void*)(&value));
		}
	}

	// Token: 0x17001131 RID: 4401
	// (get) Token: 0x0600335C RID: 13148 RVA: 0x00111BFC File Offset: 0x0010FDFC
	// (set) Token: 0x0600335D RID: 13149 RVA: 0x00111C1A File Offset: 0x0010FE1A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064, (void*)(&value));
		}
	}

	// Token: 0x04002886 RID: 10374
	private static readonly IntPtr NativeFieldInfoPtr_0C682AB2EF0F1E326972C95528BBDE965F5D2DA9232E7A946F6E8A978A2871B5;

	// Token: 0x04002887 RID: 10375
	private static readonly IntPtr NativeFieldInfoPtr_11047585FE102FBB5CADB42446612A578D88C6EF5ED076BB7AC360C4F9E4373D;

	// Token: 0x04002888 RID: 10376
	private static readonly IntPtr NativeFieldInfoPtr_21AFB7EF8B4B88C006C54601484BC15AE5A8DBD2C0DD8C6622109208F8511B82;

	// Token: 0x04002889 RID: 10377
	private static readonly IntPtr NativeFieldInfoPtr_24F70FC64555D9B7646AD4C0EEB8DF5286779F0E39C15ACA61305BC4A5E40BE6;

	// Token: 0x0400288A RID: 10378
	private static readonly IntPtr NativeFieldInfoPtr_28045F5AB2D9A9593F1D95B0FCB77E7F5F5435DD654BAFEF68972344B51C71BD;

	// Token: 0x0400288B RID: 10379
	private static readonly IntPtr NativeFieldInfoPtr_28057B619BAF672A05E1585ED28F174E67FE946D81BDAA0691F07AB772057B02;

	// Token: 0x0400288C RID: 10380
	private static readonly IntPtr NativeFieldInfoPtr_2809A17B374DF1926EA539548F5B3750AA8ADB2BD59F5066AD6F9D439A231122;

	// Token: 0x0400288D RID: 10381
	private static readonly IntPtr NativeFieldInfoPtr_2AE470BFECE0EB971895252403237B3B989F74AD83E2B858E9CEA0482E776123;

	// Token: 0x0400288E RID: 10382
	private static readonly IntPtr NativeFieldInfoPtr_2BA62518D59E3AF30E09E458218C4A05E5DFA2949B8B8F9B5E68CC793DBFA882;

	// Token: 0x0400288F RID: 10383
	private static readonly IntPtr NativeFieldInfoPtr_2D902EC9D8EA71E1193C1C8315B1553D5154744F651BD366F1E1F437F6594A94;

	// Token: 0x04002890 RID: 10384
	private static readonly IntPtr NativeFieldInfoPtr_3B3045573362001FA1CDA1F381A331DB2A88DD59FDD9C497404D59995AA377EA;

	// Token: 0x04002891 RID: 10385
	private static readonly IntPtr NativeFieldInfoPtr_3EB9B3AB77D567D5CEBF38C4C91CDF79845F0691D47A516CE6981BF091025179;

	// Token: 0x04002892 RID: 10386
	private static readonly IntPtr NativeFieldInfoPtr_499E4F5C84E20C7347E10100E0EC90C1945EA21C7C80809E4F7F474179B39DF6;

	// Token: 0x04002893 RID: 10387
	private static readonly IntPtr NativeFieldInfoPtr_540CD885F06B2760118EA5544E069ACE0C5D184B85D9D104417C14F1E536376D;

	// Token: 0x04002894 RID: 10388
	private static readonly IntPtr NativeFieldInfoPtr_58E18897FE5FF048E82310FB4F57ADB2D53AEE59CB49B1E7094439808A1EF3F6;

	// Token: 0x04002895 RID: 10389
	private static readonly IntPtr NativeFieldInfoPtr_5B7F03A977BE72EBD5C1702238238AEB01DFFB019B05EFAAC147EF886732EDC7;

	// Token: 0x04002896 RID: 10390
	private static readonly IntPtr NativeFieldInfoPtr_652CA39E9310E001C2C4AF271610032A5638C58598F727066CCF4E666D424CD4;

	// Token: 0x04002897 RID: 10391
	private static readonly IntPtr NativeFieldInfoPtr_6536D9B2447DFCF9BA37F9E5A7FAB08CB5552C5AD5B20E019AEC4872283A542A;

	// Token: 0x04002898 RID: 10392
	private static readonly IntPtr NativeFieldInfoPtr_77186ED8B389D5640B5AFAC4A22526ABA2422DCBE2986D0032E3B035D175758D;

	// Token: 0x04002899 RID: 10393
	private static readonly IntPtr NativeFieldInfoPtr_8A36CBC1D17EC6E1CCFE7D67F79FA9C8B2D7A41B04DD58A76970CEDC8189210D;

	// Token: 0x0400289A RID: 10394
	private static readonly IntPtr NativeFieldInfoPtr_8D4DC488705859D6A837A660BDBA9E88D1BD229BC39DB97734072D04BD513ECD;

	// Token: 0x0400289B RID: 10395
	private static readonly IntPtr NativeFieldInfoPtr_92E9BC30656BF079FC6B0A200B019FF46941857D786F4C391470394CFDC95F0B;

	// Token: 0x0400289C RID: 10396
	private static readonly IntPtr NativeFieldInfoPtr_9DA6B2C4638D1DC7611B7F458BBFE7FD49FE1B36B67239B00B8A051F4E49558F;

	// Token: 0x0400289D RID: 10397
	private static readonly IntPtr NativeFieldInfoPtr_AD6E77E234021D825C77689D82D414CDA3ABAE1ACC346D4BA2D6B1876CFC5FBC;

	// Token: 0x0400289E RID: 10398
	private static readonly IntPtr NativeFieldInfoPtr_B21FC5E8DB69C99CDEFB2C460E7C26D2D29A5ADC302365C59766D13688236919;

	// Token: 0x0400289F RID: 10399
	private static readonly IntPtr NativeFieldInfoPtr_B6E5AC1B0927F4259775820D36453E7BD957F110874896C133234263D312D88E;

	// Token: 0x040028A0 RID: 10400
	private static readonly IntPtr NativeFieldInfoPtr_C332DD23F2CF4DE6107A93045ACACD787E2D9EB18B213298B98F23357F4FEA41;

	// Token: 0x040028A1 RID: 10401
	private static readonly IntPtr NativeFieldInfoPtr_C3B2BED2599F3C79640DE44BA4EC7AEBB4856DBF74059DF382CF1D3026D272DA;

	// Token: 0x040028A2 RID: 10402
	private static readonly IntPtr NativeFieldInfoPtr_D1D9AF18AFC4E3074AF5E4C44B81B73889D033D7AF6DFEB387BBCC76B36FE8B9;

	// Token: 0x040028A3 RID: 10403
	private static readonly IntPtr NativeFieldInfoPtr_DA285BBFE8FD0AA22C7CB92A1E911A4206CEDB14132FE3B6EE4DB32A42CAA41D;

	// Token: 0x040028A4 RID: 10404
	private static readonly IntPtr NativeFieldInfoPtr_DACC0E6568D9B10337A1A693F10D42C3175E80C378154406C6FBFA989F919F51;

	// Token: 0x040028A5 RID: 10405
	private static readonly IntPtr NativeFieldInfoPtr_DB047CC748613CCCB120DE7385E37D542A79C3BF8F0E64FE6DAD349B4D26E5D7;

	// Token: 0x040028A6 RID: 10406
	private static readonly IntPtr NativeFieldInfoPtr_DB7DD2341DB9D4574E432AAAFF03FB0A3E8FF2F645A337077EDF0C6FE902E660;

	// Token: 0x040028A7 RID: 10407
	private static readonly IntPtr NativeFieldInfoPtr_DBBF94CCF4250B303976041627BB8FC302CE57D55373C469F41F97318412037D;

	// Token: 0x040028A8 RID: 10408
	private static readonly IntPtr NativeFieldInfoPtr_DD4E9C7C140CABCA5A25F4DA1F6F5BAC5D74E4568F954BF728471E711A35163E;

	// Token: 0x040028A9 RID: 10409
	private static readonly IntPtr NativeFieldInfoPtr_EC3DA4AD81BE65581D24158F5E1FCDA45D908C27EC29FDFA744995062C501501;

	// Token: 0x040028AA RID: 10410
	private static readonly IntPtr NativeFieldInfoPtr_EE2DCBE09BA7FF21BF36DD7FC218E094C9B3EF228148D28D21D77A0FE51553C6;

	// Token: 0x040028AB RID: 10411
	private static readonly IntPtr NativeFieldInfoPtr_F1A5C5E949D525C31B086947AF16513F4999646B513457629847081D039048ED;

	// Token: 0x040028AC RID: 10412
	private static readonly IntPtr NativeFieldInfoPtr_FFF813C50ED1BEC943E2CA58860CC34E0A14A5C0E858B97C7670A384005CC064;

	// Token: 0x040028AD RID: 10413
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x0200028E RID: 654
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=6")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_6
	{
		// Token: 0x0600335E RID: 13150 RVA: 0x00111C2A File Offset: 0x0010FE2A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_6()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=6");
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x00111C40 File Offset: 0x0010FE40
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200028F RID: 655
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=12")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_12
	{
		// Token: 0x06003360 RID: 13152 RVA: 0x00111C52 File Offset: 0x0010FE52
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_12()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=12");
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x00111C68 File Offset: 0x0010FE68
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000290 RID: 656
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=16")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_16
	{
		// Token: 0x06003362 RID: 13154 RVA: 0x00111C7A File Offset: 0x0010FE7A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_16()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=16");
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x00111C90 File Offset: 0x0010FE90
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000291 RID: 657
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=20")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_20
	{
		// Token: 0x06003364 RID: 13156 RVA: 0x00111CA2 File Offset: 0x0010FEA2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_20()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=20");
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x00111CB8 File Offset: 0x0010FEB8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000292 RID: 658
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=24")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_24
	{
		// Token: 0x06003366 RID: 13158 RVA: 0x00111CCA File Offset: 0x0010FECA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_24()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=24");
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x00111CE0 File Offset: 0x0010FEE0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000293 RID: 659
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=28")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_28
	{
		// Token: 0x06003368 RID: 13160 RVA: 0x00111CF2 File Offset: 0x0010FEF2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_28()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=28");
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x00111D08 File Offset: 0x0010FF08
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000294 RID: 660
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=32")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_32
	{
		// Token: 0x0600336A RID: 13162 RVA: 0x00111D1A File Offset: 0x0010FF1A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_32()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=32");
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x00111D30 File Offset: 0x0010FF30
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000295 RID: 661
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=36")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_36
	{
		// Token: 0x0600336C RID: 13164 RVA: 0x00111D42 File Offset: 0x0010FF42
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_36()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=36");
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x00111D58 File Offset: 0x0010FF58
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000296 RID: 662
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=38")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_38
	{
		// Token: 0x0600336E RID: 13166 RVA: 0x00111D6A File Offset: 0x0010FF6A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_38()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_38>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=38");
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x00111D80 File Offset: 0x0010FF80
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_38>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000297 RID: 663
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=40")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_40
	{
		// Token: 0x06003370 RID: 13168 RVA: 0x00111D92 File Offset: 0x0010FF92
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_40()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=40");
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x00111DA8 File Offset: 0x0010FFA8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000298 RID: 664
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=44")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_44
	{
		// Token: 0x06003372 RID: 13170 RVA: 0x00111DBA File Offset: 0x0010FFBA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_44()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=44");
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x00111DD0 File Offset: 0x0010FFD0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000299 RID: 665
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=56")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_56
	{
		// Token: 0x06003374 RID: 13172 RVA: 0x00111DE2 File Offset: 0x0010FFE2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_56()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_56>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=56");
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x00111DF8 File Offset: 0x0010FFF8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_56>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029A RID: 666
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=64")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_64
	{
		// Token: 0x06003376 RID: 13174 RVA: 0x00111E0A File Offset: 0x0011000A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_64()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=64");
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x00111E20 File Offset: 0x00110020
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029B RID: 667
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=68")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_68
	{
		// Token: 0x06003378 RID: 13176 RVA: 0x00111E32 File Offset: 0x00110032
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_68()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=68");
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x00111E48 File Offset: 0x00110048
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_68>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029C RID: 668
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=112")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_112
	{
		// Token: 0x0600337A RID: 13178 RVA: 0x00111E5A File Offset: 0x0011005A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_112()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_112>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=112");
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x00111E70 File Offset: 0x00110070
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_112>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029D RID: 669
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=144")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_144
	{
		// Token: 0x0600337C RID: 13180 RVA: 0x00111E82 File Offset: 0x00110082
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_144()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=144");
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x00111E98 File Offset: 0x00110098
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029E RID: 670
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=416")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_416
	{
		// Token: 0x0600337E RID: 13182 RVA: 0x00111EAA File Offset: 0x001100AA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_416()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=416");
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x00111EC0 File Offset: 0x001100C0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_416>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200029F RID: 671
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=664")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_664
	{
		// Token: 0x06003380 RID: 13184 RVA: 0x00111ED2 File Offset: 0x001100D2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_664()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_664>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=664");
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x00111EE8 File Offset: 0x001100E8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_664>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020002A0 RID: 672
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=960")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_960
	{
		// Token: 0x06003382 RID: 13186 RVA: 0x00111EFA File Offset: 0x001100FA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_960()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=960");
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00111F10 File Offset: 0x00110110
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_960>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020002A1 RID: 673
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=1212")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_1212
	{
		// Token: 0x06003384 RID: 13188 RVA: 0x00111F22 File Offset: 0x00110122
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_1212()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_1212>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=1212");
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x00111F38 File Offset: 0x00110138
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_1212>.NativeClassPtr, ref this));
		}
	}
}
