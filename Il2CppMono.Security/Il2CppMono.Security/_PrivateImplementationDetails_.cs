using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200005E RID: 94
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x060004BD RID: 1213 RVA: 0x00018FC8 File Offset: 0x000171C8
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

	// Token: 0x060004BE RID: 1214 RVA: 0x00019020 File Offset: 0x00017220
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "", "<PrivateImplementationDetails>");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr);
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100663853);
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x00002190 File Offset: 0x00000390
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000192A8 File Offset: 0x000174A8
	// (set) Token: 0x060004C1 RID: 1217 RVA: 0x000192C6 File Offset: 0x000174C6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2, (void*)(&value));
		}
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000192D8 File Offset: 0x000174D8
	// (set) Token: 0x060004C3 RID: 1219 RVA: 0x000192F6 File Offset: 0x000174F6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3132 25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3132 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5, (void*)(&value));
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00019308 File Offset: 0x00017508
	// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00019326 File Offset: 0x00017526
	public unsafe static long 290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88, (void*)(&value));
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00019338 File Offset: 0x00017538
	// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00019356 File Offset: 0x00017556
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950, (void*)(&value));
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00019368 File Offset: 0x00017568
	// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00019386 File Offset: 0x00017586
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB, (void*)(&value));
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x060004CA RID: 1226 RVA: 0x00019398 File Offset: 0x00017598
	// (set) Token: 0x060004CB RID: 1227 RVA: 0x000193B6 File Offset: 0x000175B6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D, (void*)(&value));
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x060004CC RID: 1228 RVA: 0x000193C8 File Offset: 0x000175C8
	// (set) Token: 0x060004CD RID: 1229 RVA: 0x000193E6 File Offset: 0x000175E6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174, (void*)(&value));
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x060004CE RID: 1230 RVA: 0x000193F8 File Offset: 0x000175F8
	// (set) Token: 0x060004CF RID: 1231 RVA: 0x00019416 File Offset: 0x00017616
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6, (void*)(&value));
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00019428 File Offset: 0x00017628
	// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00019446 File Offset: 0x00017646
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA, (void*)(&value));
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00019458 File Offset: 0x00017658
	// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00019476 File Offset: 0x00017676
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256 55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329, (void*)(&value));
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00019488 File Offset: 0x00017688
	// (set) Token: 0x060004D5 RID: 1237 RVA: 0x000194A6 File Offset: 0x000176A6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE, (void*)(&value));
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x000194B8 File Offset: 0x000176B8
	// (set) Token: 0x060004D7 RID: 1239 RVA: 0x000194D6 File Offset: 0x000176D6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456, (void*)(&value));
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000194E8 File Offset: 0x000176E8
	// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00019506 File Offset: 0x00017706
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B, (void*)(&value));
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x060004DA RID: 1242 RVA: 0x00019518 File Offset: 0x00017718
	// (set) Token: 0x060004DB RID: 1243 RVA: 0x00019536 File Offset: 0x00017736
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B, (void*)(&value));
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x060004DC RID: 1244 RVA: 0x00019548 File Offset: 0x00017748
	// (set) Token: 0x060004DD RID: 1245 RVA: 0x00019566 File Offset: 0x00017766
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7, (void*)(&value));
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x060004DE RID: 1246 RVA: 0x00019578 File Offset: 0x00017778
	// (set) Token: 0x060004DF RID: 1247 RVA: 0x00019596 File Offset: 0x00017796
	public unsafe static long 6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426, (void*)(&value));
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000195A8 File Offset: 0x000177A8
	// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000195C6 File Offset: 0x000177C6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9 684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6, (void*)(&value));
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000195D8 File Offset: 0x000177D8
	// (set) Token: 0x060004E3 RID: 1251 RVA: 0x000195F6 File Offset: 0x000177F6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31, (void*)(&value));
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00019608 File Offset: 0x00017808
	// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00019626 File Offset: 0x00017826
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B, (void*)(&value));
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00019638 File Offset: 0x00017838
	// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00019656 File Offset: 0x00017856
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5, (void*)(&value));
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00019668 File Offset: 0x00017868
	// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00019686 File Offset: 0x00017886
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE, (void*)(&value));
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x060004EA RID: 1258 RVA: 0x00019698 File Offset: 0x00017898
	// (set) Token: 0x060004EB RID: 1259 RVA: 0x000196B6 File Offset: 0x000178B6
	public unsafe static long 992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24, (void*)(&value));
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x060004EC RID: 1260 RVA: 0x000196C8 File Offset: 0x000178C8
	// (set) Token: 0x060004ED RID: 1261 RVA: 0x000196E6 File Offset: 0x000178E6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925, (void*)(&value));
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x060004EE RID: 1262 RVA: 0x000196F8 File Offset: 0x000178F8
	// (set) Token: 0x060004EF RID: 1263 RVA: 0x00019716 File Offset: 0x00017916
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_18 9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_18 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047, (void*)(&value));
		}
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00019728 File Offset: 0x00017928
	// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00019746 File Offset: 0x00017946
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75, (void*)(&value));
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00019758 File Offset: 0x00017958
	// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00019776 File Offset: 0x00017976
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B, (void*)(&value));
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00019788 File Offset: 0x00017988
	// (set) Token: 0x060004F5 RID: 1269 RVA: 0x000197A6 File Offset: 0x000179A6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F, (void*)(&value));
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000197B8 File Offset: 0x000179B8
	// (set) Token: 0x060004F7 RID: 1271 RVA: 0x000197D6 File Offset: 0x000179D6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD, (void*)(&value));
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000197E8 File Offset: 0x000179E8
	// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00019806 File Offset: 0x00017A06
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064, (void*)(&value));
		}
	}

	// Token: 0x04000479 RID: 1145
	private static readonly IntPtr NativeFieldInfoPtr_001D686DB504E20C792EAA07FE09224A45FF328E24A80072D04D16ABC5C2B5D2;

	// Token: 0x0400047A RID: 1146
	private static readonly IntPtr NativeFieldInfoPtr_25E3E48132FBDBE9B7C0C6C54D7C10A5DE12A105AA3E5DE2A0DC808BF245B7A5;

	// Token: 0x0400047B RID: 1147
	private static readonly IntPtr NativeFieldInfoPtr_290C4A052C215D096172EB81AEE671FB3286E5C1DB5E73F96021FC09825DDB88;

	// Token: 0x0400047C RID: 1148
	private static readonly IntPtr NativeFieldInfoPtr_32D0830B8EE1D49A66F395C8EA80E02BFC07C2A12A8EA8C8B484AF02108A1950;

	// Token: 0x0400047D RID: 1149
	private static readonly IntPtr NativeFieldInfoPtr_35BF50EEF3270FD8CA09E66FC5B0481C5A151B14F6A634854E32F63633D49DCB;

	// Token: 0x0400047E RID: 1150
	private static readonly IntPtr NativeFieldInfoPtr_3C0C410618682C4DF0474E034114CC8E562F05A512B521AC367571017BDFA75D;

	// Token: 0x0400047F RID: 1151
	private static readonly IntPtr NativeFieldInfoPtr_44F5B1A2C48314502ACCBF186D1A2F9F7F176825898F32F1A2047B956194F174;

	// Token: 0x04000480 RID: 1152
	private static readonly IntPtr NativeFieldInfoPtr_4800FBFC4566EB02D1727A4B1C949CCBC7535C216A0766564C199308631B5DD6;

	// Token: 0x04000481 RID: 1153
	private static readonly IntPtr NativeFieldInfoPtr_533B8C444F951E83EFF7305E3807B66CE0005DE0A2D0A44873C130895A3BE6AA;

	// Token: 0x04000482 RID: 1154
	private static readonly IntPtr NativeFieldInfoPtr_55D0BF716B334D123E0088CFB3F8E2FEA17AF5025BB527F95EEB09BA978EA329;

	// Token: 0x04000483 RID: 1155
	private static readonly IntPtr NativeFieldInfoPtr_59BE5A634187B8A57216EFF5371A47732C05744B1C1A0A6382A6D5622C9FFDCE;

	// Token: 0x04000484 RID: 1156
	private static readonly IntPtr NativeFieldInfoPtr_5DF6E0E2761359D30A8275058E299FCC0381534545F55CF43E41983F5D4C9456;

	// Token: 0x04000485 RID: 1157
	private static readonly IntPtr NativeFieldInfoPtr_5F8C6B3C66B972606D85E7651F67ADBD02E8316876884674E8328FA710747E5B;

	// Token: 0x04000486 RID: 1158
	private static readonly IntPtr NativeFieldInfoPtr_60C6ED13AF98DBFEEDA8F8197FFFCC349BB04395CC81DF0D477CBC57BF5B398B;

	// Token: 0x04000487 RID: 1159
	private static readonly IntPtr NativeFieldInfoPtr_64B3E7D737AFF47D4C3BBD81D2D06D697DDD8EB60F29E13E4425D19D8BBCA1F7;

	// Token: 0x04000488 RID: 1160
	private static readonly IntPtr NativeFieldInfoPtr_6772A9B8BF207A3CFE6EE68769D6985B69522183F24A2A3D41BC3B4602953426;

	// Token: 0x04000489 RID: 1161
	private static readonly IntPtr NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6;

	// Token: 0x0400048A RID: 1162
	private static readonly IntPtr NativeFieldInfoPtr_6AA56C4BCD208911792AD24C7681FEFB93BED51903AFC54860C9BD37E41E5A31;

	// Token: 0x0400048B RID: 1163
	private static readonly IntPtr NativeFieldInfoPtr_796E63069E193A008CB4E85573AA1FE53C5F4E58B42A7F61FD0EEE1D89B5120B;

	// Token: 0x0400048C RID: 1164
	private static readonly IntPtr NativeFieldInfoPtr_7C8975E1E60A5C8337F28EDF8C33C3B180360B7279644A9BC1AF3C51E6220BF5;

	// Token: 0x0400048D RID: 1165
	private static readonly IntPtr NativeFieldInfoPtr_850D7367E4FB0766E2CBC3ACF5AB42B4E98348E58E5A789845D4FCCDB63D2AEE;

	// Token: 0x0400048E RID: 1166
	private static readonly IntPtr NativeFieldInfoPtr_992F16C986809AB68C7466CC3EC6F12B2506A962EA539753E5D84A2FB7FF8A24;

	// Token: 0x0400048F RID: 1167
	private static readonly IntPtr NativeFieldInfoPtr_9A65C09A11757751BFED67A414E00B188DC4C7757FCB6CBD33A916DDE4A3D925;

	// Token: 0x04000490 RID: 1168
	private static readonly IntPtr NativeFieldInfoPtr_9ACEFCC0C950280B64AB9E045E38C34ABF71EC70A0DC61B9C621C6BFB4F78047;

	// Token: 0x04000491 RID: 1169
	private static readonly IntPtr NativeFieldInfoPtr_B1E34F4A11EE411B83415EF0B252A0B2BBCFCAC2E592865E09C12E4252C93A75;

	// Token: 0x04000492 RID: 1170
	private static readonly IntPtr NativeFieldInfoPtr_C92FAD7F348A682E7D5B7E74C76B5D019174EE7BC87545B25A1FDD49FBCC2D0B;

	// Token: 0x04000493 RID: 1171
	private static readonly IntPtr NativeFieldInfoPtr_E17B8359E685992B0DE6242AAA24FCB7404173CBB7FF8646FF7D658139F41B5F;

	// Token: 0x04000494 RID: 1172
	private static readonly IntPtr NativeFieldInfoPtr_F83B332BE4E6A5A4B1C56AAF6DB52657DA495E149870057D8590AB9D7A6167AD;

	// Token: 0x04000495 RID: 1173
	private static readonly IntPtr NativeFieldInfoPtr_FB6D7301FFDCB5FBA5807A19B4F0606947897C1105240B6BBA815352DBBE2064;

	// Token: 0x04000496 RID: 1174
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x0200005F RID: 95
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=3")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_3
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x00019816 File Offset: 0x00017A16
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_3()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=3");
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001982C File Offset: 0x00017A2C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000060 RID: 96
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=9")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_9
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x0001983E File Offset: 0x00017A3E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_9()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=9");
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00019854 File Offset: 0x00017A54
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000061 RID: 97
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=10")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_10
	{
		// Token: 0x060004FE RID: 1278 RVA: 0x00019866 File Offset: 0x00017A66
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_10()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=10");
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001987C File Offset: 0x00017A7C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000062 RID: 98
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=18")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_18
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x0001988E File Offset: 0x00017A8E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_18()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=18");
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000198A4 File Offset: 0x00017AA4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_18>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000063 RID: 99
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=20")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_20
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x000198B6 File Offset: 0x00017AB6
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_20()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=20");
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000198CC File Offset: 0x00017ACC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_20>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000064 RID: 100
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=32")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_32
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x000198DE File Offset: 0x00017ADE
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_32()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=32");
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000198F4 File Offset: 0x00017AF4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000065 RID: 101
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=48")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_48
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x00019906 File Offset: 0x00017B06
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_48()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=48");
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001991C File Offset: 0x00017B1C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000066 RID: 102
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=64")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_64
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x0001992E File Offset: 0x00017B2E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_64()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=64");
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00019944 File Offset: 0x00017B44
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000067 RID: 103
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=256")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_256
	{
		// Token: 0x0600050A RID: 1290 RVA: 0x00019956 File Offset: 0x00017B56
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_256()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=256");
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001996C File Offset: 0x00017B6C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000068 RID: 104
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=3132")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_3132
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x0001997E File Offset: 0x00017B7E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_3132()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3132>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=3132");
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00019994 File Offset: 0x00017B94
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_3132>.NativeClassPtr, ref this));
		}
	}
}
