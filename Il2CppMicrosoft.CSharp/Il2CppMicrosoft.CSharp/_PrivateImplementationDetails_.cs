using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x020000E7 RID: 231
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x06000B3B RID: 2875 RVA: 0x0004279C File Offset: 0x0004099C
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

	// Token: 0x06000B3C RID: 2876 RVA: 0x000427F4 File Offset: 0x000409F4
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "", "<PrivateImplementationDetails>");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr);
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100664887);
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x000020F4 File Offset: 0x000002F4
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00042D60 File Offset: 0x00040F60
	// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00042D7E File Offset: 0x00040F7E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E, (void*)(&value));
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00042D90 File Offset: 0x00040F90
	// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00042DAE File Offset: 0x00040FAE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D, (void*)(&value));
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00042DC0 File Offset: 0x00040FC0
	// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00042DDE File Offset: 0x00040FDE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3, (void*)(&value));
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00042DF0 File Offset: 0x00040FF0
	// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00042E0E File Offset: 0x0004100E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02, (void*)(&value));
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00042E20 File Offset: 0x00041020
	// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00042E3E File Offset: 0x0004103E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA, (void*)(&value));
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00042E50 File Offset: 0x00041050
	// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00042E6E File Offset: 0x0004106E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372, (void*)(&value));
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00042E80 File Offset: 0x00041080
	// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00042E9E File Offset: 0x0004109E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385, (void*)(&value));
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06000B4C RID: 2892 RVA: 0x00042EB0 File Offset: 0x000410B0
	// (set) Token: 0x06000B4D RID: 2893 RVA: 0x00042ECE File Offset: 0x000410CE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752, (void*)(&value));
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00042EE0 File Offset: 0x000410E0
	// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00042EFE File Offset: 0x000410FE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B, (void*)(&value));
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00042F10 File Offset: 0x00041110
	// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00042F2E File Offset: 0x0004112E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67, (void*)(&value));
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00042F40 File Offset: 0x00041140
	// (set) Token: 0x06000B53 RID: 2899 RVA: 0x00042F5E File Offset: 0x0004115E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF, (void*)(&value));
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00042F70 File Offset: 0x00041170
	// (set) Token: 0x06000B55 RID: 2901 RVA: 0x00042F8E File Offset: 0x0004118E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119, (void*)(&value));
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00042FA0 File Offset: 0x000411A0
	// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00042FBE File Offset: 0x000411BE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C, (void*)(&value));
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00042FD0 File Offset: 0x000411D0
	// (set) Token: 0x06000B59 RID: 2905 RVA: 0x00042FEE File Offset: 0x000411EE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC, (void*)(&value));
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00043000 File Offset: 0x00041200
	// (set) Token: 0x06000B5B RID: 2907 RVA: 0x0004301E File Offset: 0x0004121E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78, (void*)(&value));
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00043030 File Offset: 0x00041230
	// (set) Token: 0x06000B5D RID: 2909 RVA: 0x0004304E File Offset: 0x0004124E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E, (void*)(&value));
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00043060 File Offset: 0x00041260
	// (set) Token: 0x06000B5F RID: 2911 RVA: 0x0004307E File Offset: 0x0004127E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475, (void*)(&value));
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06000B60 RID: 2912 RVA: 0x00043090 File Offset: 0x00041290
	// (set) Token: 0x06000B61 RID: 2913 RVA: 0x000430AE File Offset: 0x000412AE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A, (void*)(&value));
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000430C0 File Offset: 0x000412C0
	// (set) Token: 0x06000B63 RID: 2915 RVA: 0x000430DE File Offset: 0x000412DE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3, (void*)(&value));
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06000B64 RID: 2916 RVA: 0x000430F0 File Offset: 0x000412F0
	// (set) Token: 0x06000B65 RID: 2917 RVA: 0x0004310E File Offset: 0x0004130E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE, (void*)(&value));
		}
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00043120 File Offset: 0x00041320
	// (set) Token: 0x06000B67 RID: 2919 RVA: 0x0004313E File Offset: 0x0004133E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2, (void*)(&value));
		}
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00043150 File Offset: 0x00041350
	// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0004316E File Offset: 0x0004136E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE, (void*)(&value));
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00043180 File Offset: 0x00041380
	// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0004319E File Offset: 0x0004139E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867, (void*)(&value));
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06000B6C RID: 2924 RVA: 0x000431B0 File Offset: 0x000413B0
	// (set) Token: 0x06000B6D RID: 2925 RVA: 0x000431CE File Offset: 0x000413CE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990, (void*)(&value));
		}
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06000B6E RID: 2926 RVA: 0x000431E0 File Offset: 0x000413E0
	// (set) Token: 0x06000B6F RID: 2927 RVA: 0x000431FE File Offset: 0x000413FE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2, (void*)(&value));
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00043210 File Offset: 0x00041410
	// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0004322E File Offset: 0x0004142E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099, (void*)(&value));
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00043240 File Offset: 0x00041440
	// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0004325E File Offset: 0x0004145E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1, (void*)(&value));
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00043270 File Offset: 0x00041470
	// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0004328E File Offset: 0x0004148E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C, (void*)(&value));
		}
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000432A0 File Offset: 0x000414A0
	// (set) Token: 0x06000B77 RID: 2935 RVA: 0x000432BE File Offset: 0x000414BE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C, (void*)(&value));
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000432D0 File Offset: 0x000414D0
	// (set) Token: 0x06000B79 RID: 2937 RVA: 0x000432EE File Offset: 0x000414EE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26, (void*)(&value));
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00043300 File Offset: 0x00041500
	// (set) Token: 0x06000B7B RID: 2939 RVA: 0x0004331E File Offset: 0x0004151E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97, (void*)(&value));
		}
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00043330 File Offset: 0x00041530
	// (set) Token: 0x06000B7D RID: 2941 RVA: 0x0004334E File Offset: 0x0004154E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB, (void*)(&value));
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00043360 File Offset: 0x00041560
	// (set) Token: 0x06000B7F RID: 2943 RVA: 0x0004337E File Offset: 0x0004157E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6, (void*)(&value));
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00043390 File Offset: 0x00041590
	// (set) Token: 0x06000B81 RID: 2945 RVA: 0x000433AE File Offset: 0x000415AE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9, (void*)(&value));
		}
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06000B82 RID: 2946 RVA: 0x000433C0 File Offset: 0x000415C0
	// (set) Token: 0x06000B83 RID: 2947 RVA: 0x000433DE File Offset: 0x000415DE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425, (void*)(&value));
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x06000B84 RID: 2948 RVA: 0x000433F0 File Offset: 0x000415F0
	// (set) Token: 0x06000B85 RID: 2949 RVA: 0x0004340E File Offset: 0x0004160E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE, (void*)(&value));
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00043420 File Offset: 0x00041620
	// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0004343E File Offset: 0x0004163E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C, (void*)(&value));
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00043450 File Offset: 0x00041650
	// (set) Token: 0x06000B89 RID: 2953 RVA: 0x0004346E File Offset: 0x0004166E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03, (void*)(&value));
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00043480 File Offset: 0x00041680
	// (set) Token: 0x06000B8B RID: 2955 RVA: 0x0004349E File Offset: 0x0004169E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF, (void*)(&value));
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x000434B0 File Offset: 0x000416B0
	// (set) Token: 0x06000B8D RID: 2957 RVA: 0x000434CE File Offset: 0x000416CE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F, (void*)(&value));
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x000434E0 File Offset: 0x000416E0
	// (set) Token: 0x06000B8F RID: 2959 RVA: 0x000434FE File Offset: 0x000416FE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996, (void*)(&value));
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00043510 File Offset: 0x00041710
	// (set) Token: 0x06000B91 RID: 2961 RVA: 0x0004352E File Offset: 0x0004172E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009, (void*)(&value));
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00043540 File Offset: 0x00041740
	// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0004355E File Offset: 0x0004175E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D, (void*)(&value));
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00043570 File Offset: 0x00041770
	// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0004358E File Offset: 0x0004178E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB, (void*)(&value));
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000435A0 File Offset: 0x000417A0
	// (set) Token: 0x06000B97 RID: 2967 RVA: 0x000435BE File Offset: 0x000417BE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0, (void*)(&value));
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06000B98 RID: 2968 RVA: 0x000435D0 File Offset: 0x000417D0
	// (set) Token: 0x06000B99 RID: 2969 RVA: 0x000435EE File Offset: 0x000417EE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9, (void*)(&value));
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00043600 File Offset: 0x00041800
	// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0004361E File Offset: 0x0004181E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281, (void*)(&value));
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00043630 File Offset: 0x00041830
	// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0004364E File Offset: 0x0004184E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2, (void*)(&value));
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00043660 File Offset: 0x00041860
	// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0004367E File Offset: 0x0004187E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA, (void*)(&value));
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00043690 File Offset: 0x00041890
	// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x000436AE File Offset: 0x000418AE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525, (void*)(&value));
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x000436C0 File Offset: 0x000418C0
	// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x000436DE File Offset: 0x000418DE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931, (void*)(&value));
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x000436F0 File Offset: 0x000418F0
	// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x0004370E File Offset: 0x0004190E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82, (void*)(&value));
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00043720 File Offset: 0x00041920
	// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x0004373E File Offset: 0x0004193E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7, (void*)(&value));
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00043750 File Offset: 0x00041950
	// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x0004376E File Offset: 0x0004196E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104 C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B, (void*)(&value));
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00043780 File Offset: 0x00041980
	// (set) Token: 0x06000BAB RID: 2987 RVA: 0x0004379E File Offset: 0x0004199E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07, (void*)(&value));
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000437B0 File Offset: 0x000419B0
	// (set) Token: 0x06000BAD RID: 2989 RVA: 0x000437CE File Offset: 0x000419CE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392, (void*)(&value));
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000437E0 File Offset: 0x000419E0
	// (set) Token: 0x06000BAF RID: 2991 RVA: 0x000437FE File Offset: 0x000419FE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D, (void*)(&value));
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00043810 File Offset: 0x00041A10
	// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x0004382E File Offset: 0x00041A2E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC, (void*)(&value));
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00043840 File Offset: 0x00041A40
	// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x0004385E File Offset: 0x00041A5E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6, (void*)(&value));
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00043870 File Offset: 0x00041A70
	// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0004388E File Offset: 0x00041A8E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1, (void*)(&value));
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x000438A0 File Offset: 0x00041AA0
	// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x000438BE File Offset: 0x00041ABE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A, (void*)(&value));
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x000438D0 File Offset: 0x00041AD0
	// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000438EE File Offset: 0x00041AEE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C, (void*)(&value));
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00043900 File Offset: 0x00041B00
	// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0004391E File Offset: 0x00041B1E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA, (void*)(&value));
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00043930 File Offset: 0x00041B30
	// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0004394E File Offset: 0x00041B4E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4, (void*)(&value));
		}
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00043960 File Offset: 0x00041B60
	// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0004397E File Offset: 0x00041B7E
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B, (void*)(&value));
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00043990 File Offset: 0x00041B90
	// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x000439AE File Offset: 0x00041BAE
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0, (void*)(&value));
		}
	}

	// Token: 0x04000B9C RID: 2972
	private static readonly IntPtr NativeFieldInfoPtr_034D030BD7197B721DA1D187CFD785685B3F4500C4A8D5A7223C8035E35D3C1E;

	// Token: 0x04000B9D RID: 2973
	private static readonly IntPtr NativeFieldInfoPtr_0DA448AA9DED052D58C85210C00363AD29EE2907F087602390E847A8010EC53D;

	// Token: 0x04000B9E RID: 2974
	private static readonly IntPtr NativeFieldInfoPtr_12C2775C237DA26C40C0B29CB19BFD0591CDC52FAFE7CCDB4463CACB76093FF3;

	// Token: 0x04000B9F RID: 2975
	private static readonly IntPtr NativeFieldInfoPtr_17C131F147289F6A672BA1B1685D8DCDFD6FD46E2FB6638590CCF2A79C7E6B02;

	// Token: 0x04000BA0 RID: 2976
	private static readonly IntPtr NativeFieldInfoPtr_17E5CB0FC3BC91DCA7C649F41AB01179CFE186E71880AC8C1963A883820029AA;

	// Token: 0x04000BA1 RID: 2977
	private static readonly IntPtr NativeFieldInfoPtr_19B1EC888021A1A6F736CFF4613677B95B05561C5C6B67D0D4E407846D90E372;

	// Token: 0x04000BA2 RID: 2978
	private static readonly IntPtr NativeFieldInfoPtr_1A97721D5256FDF84045CA7BDFF99C9885B125988B23EDB8182FE33126B20385;

	// Token: 0x04000BA3 RID: 2979
	private static readonly IntPtr NativeFieldInfoPtr_1B5B0585EA86D9EA80CF3DB34CE0FDEC42AFACB2C672435F8842F4D619E97752;

	// Token: 0x04000BA4 RID: 2980
	private static readonly IntPtr NativeFieldInfoPtr_1D59D5E662F9B020C1CF2A8C3E7401936E8F5F3C496E859776FAC22DE73BCC0B;

	// Token: 0x04000BA5 RID: 2981
	private static readonly IntPtr NativeFieldInfoPtr_246FFE5A442AD743A5B5E3472C0ECADD52C388FA25D68953C6B26AB7B7983C67;

	// Token: 0x04000BA6 RID: 2982
	private static readonly IntPtr NativeFieldInfoPtr_30A0D507FF8CF1D222815B1A3EFAC84E44F9C871E1806ADF1DD0D2FA8B14C0EF;

	// Token: 0x04000BA7 RID: 2983
	private static readonly IntPtr NativeFieldInfoPtr_31139A56109E614AF3CA3536E15983A7923CEEA5840BE86461D02D747C29E119;

	// Token: 0x04000BA8 RID: 2984
	private static readonly IntPtr NativeFieldInfoPtr_32E1AD6B715B7E2DC9D66677A979C3BC75CC4ECA8FC69EE3249E353D31B29F8C;

	// Token: 0x04000BA9 RID: 2985
	private static readonly IntPtr NativeFieldInfoPtr_3330D942AD1AB27B829DC6A61CFCEF3AD52A02E03C1BB61599E0741E937A0BEC;

	// Token: 0x04000BAA RID: 2986
	private static readonly IntPtr NativeFieldInfoPtr_34DD0347F04D9E6BF8FDF2537BA7D21B0AF1CAD4171F32B277EEFEC89BC14B78;

	// Token: 0x04000BAB RID: 2987
	private static readonly IntPtr NativeFieldInfoPtr_3C17C766E4B620E0FF63BC53A7809BBB41FAA78E130EB79E8B105DA63EF3174E;

	// Token: 0x04000BAC RID: 2988
	private static readonly IntPtr NativeFieldInfoPtr_45F635A25F9F2C4E25E541913BC9CF28CF6582231B94A33CFAA7FF3AE55D7475;

	// Token: 0x04000BAD RID: 2989
	private static readonly IntPtr NativeFieldInfoPtr_46E897BC5EFA3225C2B532AC0AA33307F10B550F93FDD70A8BE4C23915C8871A;

	// Token: 0x04000BAE RID: 2990
	private static readonly IntPtr NativeFieldInfoPtr_47C0B7AC0C4F34BD9A10D05B1CC67F6C56300DF2F9E35713ED90C1AB149B5EF3;

	// Token: 0x04000BAF RID: 2991
	private static readonly IntPtr NativeFieldInfoPtr_4AEFF5B11A69B2257D073940530E6A8B8BBE9B77E3CB5EF439EACAF9D25D48FE;

	// Token: 0x04000BB0 RID: 2992
	private static readonly IntPtr NativeFieldInfoPtr_5BF250E3DA986D808C3A0DA7E10FBD0CBDEE2B2F7FBD61F29A96428BB1C6D0A2;

	// Token: 0x04000BB1 RID: 2993
	private static readonly IntPtr NativeFieldInfoPtr_5DC6C3D67FD0728C2362F26B6C6345DB844E436450ED25C09C14316CE77D95FE;

	// Token: 0x04000BB2 RID: 2994
	private static readonly IntPtr NativeFieldInfoPtr_61E45330EE173D3BB95B93FE3770037DF509B8C210FEFD61D73C143A0AC4F867;

	// Token: 0x04000BB3 RID: 2995
	private static readonly IntPtr NativeFieldInfoPtr_63433F38081FDF59F5342EB4E0D6A7BC1B3F1F8080BA3022245A1172EE6A9990;

	// Token: 0x04000BB4 RID: 2996
	private static readonly IntPtr NativeFieldInfoPtr_6399F6D863B08F4652B342C2E1350B4C01E291332D9D84D84B575BF7272897D2;

	// Token: 0x04000BB5 RID: 2997
	private static readonly IntPtr NativeFieldInfoPtr_6432E60951DDFD258FF5DF58BCA93C084C7E6DFCB09B13AC8AEC28C8998BE099;

	// Token: 0x04000BB6 RID: 2998
	private static readonly IntPtr NativeFieldInfoPtr_6778C7AF4C93F6924B9CB9FD4A500B1F24DF8032163EBF8326093D566CCD3EC1;

	// Token: 0x04000BB7 RID: 2999
	private static readonly IntPtr NativeFieldInfoPtr_699F92256642985AB5AAB4F2128EE26AC34762A1211AC80A9F85B141B2601A6C;

	// Token: 0x04000BB8 RID: 3000
	private static readonly IntPtr NativeFieldInfoPtr_6D86F0518ACE4CDF07BA3BB1423E611DCF324F2CA8286C789CB5871E4D09879C;

	// Token: 0x04000BB9 RID: 3001
	private static readonly IntPtr NativeFieldInfoPtr_6EDFA2BDF2DBC53266B39D958DD044FCD2B0E3E689A1DE0D2A86736865D33F26;

	// Token: 0x04000BBA RID: 3002
	private static readonly IntPtr NativeFieldInfoPtr_70908135495C7CD1A313BC7C4183A8AB42AF577C8DB66DB961DA296156BCBB97;

	// Token: 0x04000BBB RID: 3003
	private static readonly IntPtr NativeFieldInfoPtr_73E59D8EA98D70030C290852357D239EF3D33D95DC20E8DE9FF8E0BE8B879AFB;

	// Token: 0x04000BBC RID: 3004
	private static readonly IntPtr NativeFieldInfoPtr_7547CC0BF2910A105C900FEA82DE6C448B58B89BAF0A16ABA28C7B2BEE4753D6;

	// Token: 0x04000BBD RID: 3005
	private static readonly IntPtr NativeFieldInfoPtr_7616BEF852546E7EAAD05CDD01939807C1D442DC2911E2F9CEA1669A126B40B9;

	// Token: 0x04000BBE RID: 3006
	private static readonly IntPtr NativeFieldInfoPtr_78A5655D9954BD7AC11C240F390FF5093B3BEC3B92F1E28A735DBEEBDA88B425;

	// Token: 0x04000BBF RID: 3007
	private static readonly IntPtr NativeFieldInfoPtr_7A3ABABAEB798FD4AD32ADB6712E0DE33797B0282FCC5B2A74A776A67398A1FE;

	// Token: 0x04000BC0 RID: 3008
	private static readonly IntPtr NativeFieldInfoPtr_7AF2C69D370561267BDE57B1A865572CB8E8DC13B708E9C38FA77F8D622DA46C;

	// Token: 0x04000BC1 RID: 3009
	private static readonly IntPtr NativeFieldInfoPtr_7EE21C8076FBA02D529FB3825DCA57ACF9BBDB96726E939BA8C4C3E7A44A2B03;

	// Token: 0x04000BC2 RID: 3010
	private static readonly IntPtr NativeFieldInfoPtr_85C1E57CE0C651A8AB17A61A5FF22A91C012020CE2CD14F252B6143542E3F4DF;

	// Token: 0x04000BC3 RID: 3011
	private static readonly IntPtr NativeFieldInfoPtr_885BA5B304997D24CCE18C89B907F3DD8D318DFE771CFEC286E447ED17C4572F;

	// Token: 0x04000BC4 RID: 3012
	private static readonly IntPtr NativeFieldInfoPtr_8EC26989CC6187FC2D86BF90DD75F110034505F6F4A1514876EAE9C96D256996;

	// Token: 0x04000BC5 RID: 3013
	private static readonly IntPtr NativeFieldInfoPtr_926C0F6F68E9E4F28668D1D10493DC21384192BEF61058ED3B3C9744A150A009;

	// Token: 0x04000BC6 RID: 3014
	private static readonly IntPtr NativeFieldInfoPtr_986117A9A20258FBF5CF91A1FAA6F05C6FC2743E2F7D3622D86687747E261C3D;

	// Token: 0x04000BC7 RID: 3015
	private static readonly IntPtr NativeFieldInfoPtr_988E02E7D808CAD2352A2C9D7B2797E377DAD2FE6AFD9DEA3B3DC35474C726CB;

	// Token: 0x04000BC8 RID: 3016
	private static readonly IntPtr NativeFieldInfoPtr_AB8B116D23EF1F49DEFB9A150F8F43667E4E9A044C3D6CC3C0F1B9257D0997F0;

	// Token: 0x04000BC9 RID: 3017
	private static readonly IntPtr NativeFieldInfoPtr_B2E45C7CE6E73FBC15003F551F553642A47FDA214684842566BC9D226AAC66D9;

	// Token: 0x04000BCA RID: 3018
	private static readonly IntPtr NativeFieldInfoPtr_B447A916688D505C505AE1C0AFDD6205F027A0709135BD41D0BD18D1D1F7A281;

	// Token: 0x04000BCB RID: 3019
	private static readonly IntPtr NativeFieldInfoPtr_B613A50A82D1C1405EF684F7D8C59FBF6F58D269A507934D23057A86E08151B2;

	// Token: 0x04000BCC RID: 3020
	private static readonly IntPtr NativeFieldInfoPtr_B9EC039786088F79B2B33DDB8F2A9BB419186D64075D86CB7BF27D34877195BA;

	// Token: 0x04000BCD RID: 3021
	private static readonly IntPtr NativeFieldInfoPtr_BA88C39BAA8B7A710D50DFF6E66005CA384FDC8693000C03F6DA89F8C8455525;

	// Token: 0x04000BCE RID: 3022
	private static readonly IntPtr NativeFieldInfoPtr_BF50E0215BB1F0E5EBCAA51EBC4DA7F15EFA825042831AA8E1B75ACB6739F931;

	// Token: 0x04000BCF RID: 3023
	private static readonly IntPtr NativeFieldInfoPtr_C03AAD9561D1E2378A7C7CA6E44FB3E10831B2DBC9E0DA0FD28BD6466C8AAA82;

	// Token: 0x04000BD0 RID: 3024
	private static readonly IntPtr NativeFieldInfoPtr_C3D5071A3268CF5213E0D529D42DE78749565D8D31322BB1F18DC707136314E7;

	// Token: 0x04000BD1 RID: 3025
	private static readonly IntPtr NativeFieldInfoPtr_C93CEDF33C42465BF6B93ED66FC9147EFCDE83274B61A58782B4E323D343AE3B;

	// Token: 0x04000BD2 RID: 3026
	private static readonly IntPtr NativeFieldInfoPtr_D67262609353ACE69492197ABFB4F57FE7427D40BC49DB44D6B06E3729956B07;

	// Token: 0x04000BD3 RID: 3027
	private static readonly IntPtr NativeFieldInfoPtr_E2DFFCDC926B5ABB5F5464AF0BC98191ABF7CFA9C82E842EA9FCB13156BBF392;

	// Token: 0x04000BD4 RID: 3028
	private static readonly IntPtr NativeFieldInfoPtr_E3603D0FF3BF9E9E3F67089C42FF5A665385E0AC167D0B6E2B90B33D9A17766D;

	// Token: 0x04000BD5 RID: 3029
	private static readonly IntPtr NativeFieldInfoPtr_E9DAC2B9A141E1F7FC567FFF66DB5FCC958A00659E470DCF4C26DE24F42D10FC;

	// Token: 0x04000BD6 RID: 3030
	private static readonly IntPtr NativeFieldInfoPtr_E9F7B7DCDB9A93CAA4F3895DE850A402E39F8AF9B535A0A3B20C9158CBAF39B6;

	// Token: 0x04000BD7 RID: 3031
	private static readonly IntPtr NativeFieldInfoPtr_EAADCC247F3E55A444DD0189FA65D149487442F401A767704E260701779C90B1;

	// Token: 0x04000BD8 RID: 3032
	private static readonly IntPtr NativeFieldInfoPtr_EAD5B8F76D6EA7196A94318DB1FAABA159A6FD852C225A2DEAEE55B959E91D8A;

	// Token: 0x04000BD9 RID: 3033
	private static readonly IntPtr NativeFieldInfoPtr_EEBB65AB40B02015D93622254C2D2D689C24980CAE49E79BC7F4B2252898408C;

	// Token: 0x04000BDA RID: 3034
	private static readonly IntPtr NativeFieldInfoPtr_F2BA572E088BCD61F80A2AFF88A98BC8F15FBC8645AFED9EA25F4C2D616507CA;

	// Token: 0x04000BDB RID: 3035
	private static readonly IntPtr NativeFieldInfoPtr_F5B7EBE088B4E5232C939E146D89CE153E6A7D29F0970A4A20F57ABD525655C4;

	// Token: 0x04000BDC RID: 3036
	private static readonly IntPtr NativeFieldInfoPtr_FA21BC0C20EAF602393046370AE33E94EB9BD9ADC85F06CC0B4B97A37B29E18B;

	// Token: 0x04000BDD RID: 3037
	private static readonly IntPtr NativeFieldInfoPtr_FE10EEAE9B94C49AE6B836A83969554AA1833686180EDEF55EF0A8457AC3BDC0;

	// Token: 0x04000BDE RID: 3038
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x020000E8 RID: 232
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=12")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_12
	{
		// Token: 0x06000BC2 RID: 3010 RVA: 0x000439BE File Offset: 0x00041BBE
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_12()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=12");
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000439D4 File Offset: 0x00041BD4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000E9 RID: 233
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=13")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_13
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x000439E6 File Offset: 0x00041BE6
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_13()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=13");
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000439FC File Offset: 0x00041BFC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_13>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000EA RID: 234
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=16")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_16
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x00043A0E File Offset: 0x00041C0E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_16()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=16");
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00043A24 File Offset: 0x00041C24
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000EB RID: 235
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=20")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_20
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x00043A36 File Offset: 0x00041C36
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_20()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=20");
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00043A4C File Offset: 0x00041C4C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000EC RID: 236
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=24")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_24
	{
		// Token: 0x06000BCA RID: 3018 RVA: 0x00043A5E File Offset: 0x00041C5E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_24()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=24");
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00043A74 File Offset: 0x00041C74
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000ED RID: 237
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=28")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_28
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x00043A86 File Offset: 0x00041C86
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_28()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=28");
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00043A9C File Offset: 0x00041C9C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x020000EE RID: 238
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=104")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_104
	{
		// Token: 0x06000BCE RID: 3022 RVA: 0x00043AAE File Offset: 0x00041CAE
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_104()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=104");
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00043AC4 File Offset: 0x00041CC4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104>.NativeClassPtr, ref this));
		}
	}
}
