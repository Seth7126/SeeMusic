using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200035E RID: 862
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x060031FB RID: 12795 RVA: 0x000FE250 File Offset: 0x000FC450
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

	// Token: 0x060031FC RID: 12796 RVA: 0x000FE2A8 File Offset: 0x000FC4A8
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "", "<PrivateImplementationDetails>");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr);
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100669426);
	}

	// Token: 0x060031FD RID: 12797 RVA: 0x0000257C File Offset: 0x0000077C
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000F5B RID: 3931
	// (get) Token: 0x060031FE RID: 12798 RVA: 0x000FE468 File Offset: 0x000FC668
	// (set) Token: 0x060031FF RID: 12799 RVA: 0x000FE486 File Offset: 0x000FC686
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256 00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A, (void*)(&value));
		}
	}

	// Token: 0x17000F5C RID: 3932
	// (get) Token: 0x06003200 RID: 12800 RVA: 0x000FE498 File Offset: 0x000FC698
	// (set) Token: 0x06003201 RID: 12801 RVA: 0x000FE4B6 File Offset: 0x000FC6B6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5, (void*)(&value));
		}
	}

	// Token: 0x17000F5D RID: 3933
	// (get) Token: 0x06003202 RID: 12802 RVA: 0x000FE4C8 File Offset: 0x000FC6C8
	// (set) Token: 0x06003203 RID: 12803 RVA: 0x000FE4E6 File Offset: 0x000FC6E6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374, (void*)(&value));
		}
	}

	// Token: 0x17000F5E RID: 3934
	// (get) Token: 0x06003204 RID: 12804 RVA: 0x000FE4F8 File Offset: 0x000FC6F8
	// (set) Token: 0x06003205 RID: 12805 RVA: 0x000FE516 File Offset: 0x000FC716
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3, (void*)(&value));
		}
	}

	// Token: 0x17000F5F RID: 3935
	// (get) Token: 0x06003206 RID: 12806 RVA: 0x000FE528 File Offset: 0x000FC728
	// (set) Token: 0x06003207 RID: 12807 RVA: 0x000FE546 File Offset: 0x000FC746
	public unsafe static long 1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B, (void*)(&value));
		}
	}

	// Token: 0x17000F60 RID: 3936
	// (get) Token: 0x06003208 RID: 12808 RVA: 0x000FE558 File Offset: 0x000FC758
	// (set) Token: 0x06003209 RID: 12809 RVA: 0x000FE576 File Offset: 0x000FC776
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9 27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811, (void*)(&value));
		}
	}

	// Token: 0x17000F61 RID: 3937
	// (get) Token: 0x0600320A RID: 12810 RVA: 0x000FE588 File Offset: 0x000FC788
	// (set) Token: 0x0600320B RID: 12811 RVA: 0x000FE5A6 File Offset: 0x000FC7A6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70, (void*)(&value));
		}
	}

	// Token: 0x17000F62 RID: 3938
	// (get) Token: 0x0600320C RID: 12812 RVA: 0x000FE5B8 File Offset: 0x000FC7B8
	// (set) Token: 0x0600320D RID: 12813 RVA: 0x000FE5D6 File Offset: 0x000FC7D6
	public unsafe static long 3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C, (void*)(&value));
		}
	}

	// Token: 0x17000F63 RID: 3939
	// (get) Token: 0x0600320E RID: 12814 RVA: 0x000FE5E8 File Offset: 0x000FC7E8
	// (set) Token: 0x0600320F RID: 12815 RVA: 0x000FE606 File Offset: 0x000FC806
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF, (void*)(&value));
		}
	}

	// Token: 0x17000F64 RID: 3940
	// (get) Token: 0x06003210 RID: 12816 RVA: 0x000FE618 File Offset: 0x000FC818
	// (set) Token: 0x06003211 RID: 12817 RVA: 0x000FE636 File Offset: 0x000FC836
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF, (void*)(&value));
		}
	}

	// Token: 0x17000F65 RID: 3941
	// (get) Token: 0x06003212 RID: 12818 RVA: 0x000FE648 File Offset: 0x000FC848
	// (set) Token: 0x06003213 RID: 12819 RVA: 0x000FE666 File Offset: 0x000FC866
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

	// Token: 0x17000F66 RID: 3942
	// (get) Token: 0x06003214 RID: 12820 RVA: 0x000FE678 File Offset: 0x000FC878
	// (set) Token: 0x06003215 RID: 12821 RVA: 0x000FE696 File Offset: 0x000FC896
	public unsafe static long 6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885, (void*)(&value));
		}
	}

	// Token: 0x17000F67 RID: 3943
	// (get) Token: 0x06003216 RID: 12822 RVA: 0x000FE6A8 File Offset: 0x000FC8A8
	// (set) Token: 0x06003217 RID: 12823 RVA: 0x000FE6C6 File Offset: 0x000FC8C6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3, (void*)(&value));
		}
	}

	// Token: 0x17000F68 RID: 3944
	// (get) Token: 0x06003218 RID: 12824 RVA: 0x000FE6D8 File Offset: 0x000FC8D8
	// (set) Token: 0x06003219 RID: 12825 RVA: 0x000FE6F6 File Offset: 0x000FC8F6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44 9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8, (void*)(&value));
		}
	}

	// Token: 0x17000F69 RID: 3945
	// (get) Token: 0x0600321A RID: 12826 RVA: 0x000FE708 File Offset: 0x000FC908
	// (set) Token: 0x0600321B RID: 12827 RVA: 0x000FE726 File Offset: 0x000FC926
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A, (void*)(&value));
		}
	}

	// Token: 0x17000F6A RID: 3946
	// (get) Token: 0x0600321C RID: 12828 RVA: 0x000FE738 File Offset: 0x000FC938
	// (set) Token: 0x0600321D RID: 12829 RVA: 0x000FE756 File Offset: 0x000FC956
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C, (void*)(&value));
		}
	}

	// Token: 0x17000F6B RID: 3947
	// (get) Token: 0x0600321E RID: 12830 RVA: 0x000FE768 File Offset: 0x000FC968
	// (set) Token: 0x0600321F RID: 12831 RVA: 0x000FE786 File Offset: 0x000FC986
	public unsafe static long BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859
	{
		get
		{
			long num;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859, (void*)(&value));
		}
	}

	// Token: 0x17000F6C RID: 3948
	// (get) Token: 0x06003220 RID: 12832 RVA: 0x000FE798 File Offset: 0x000FC998
	// (set) Token: 0x06003221 RID: 12833 RVA: 0x000FE7B6 File Offset: 0x000FC9B6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5, (void*)(&value));
		}
	}

	// Token: 0x17000F6D RID: 3949
	// (get) Token: 0x06003222 RID: 12834 RVA: 0x000FE7C8 File Offset: 0x000FC9C8
	// (set) Token: 0x06003223 RID: 12835 RVA: 0x000FE7E6 File Offset: 0x000FC9E6
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A, (void*)(&value));
		}
	}

	// Token: 0x040026B6 RID: 9910
	private static readonly IntPtr NativeFieldInfoPtr_00C700F38385659BA060672F86D4A9A5376EADF9ED1CABB1C63290A0FDEFE36A;

	// Token: 0x040026B7 RID: 9911
	private static readonly IntPtr NativeFieldInfoPtr_04D9D643E5A26924DC98C9906714082D395DCB17CEE9674D5EBFEC15D098C2B5;

	// Token: 0x040026B8 RID: 9912
	private static readonly IntPtr NativeFieldInfoPtr_063691760A57230E8119DF650327304D68AE1C009E476E48BE8C73DCA199D374;

	// Token: 0x040026B9 RID: 9913
	private static readonly IntPtr NativeFieldInfoPtr_07FEA8B695D401E2B3BBDA6126C123DAA87153BB12384B21272ACC90823AC9A3;

	// Token: 0x040026BA RID: 9914
	private static readonly IntPtr NativeFieldInfoPtr_1417FCAA8455DC8E3C88BF916DD5C75746A2597CC052F212A8E4394C890E012B;

	// Token: 0x040026BB RID: 9915
	private static readonly IntPtr NativeFieldInfoPtr_27625E383C3A91E8B65BC745FF5D4048C82B883CCD293B07DED697BF82733811;

	// Token: 0x040026BC RID: 9916
	private static readonly IntPtr NativeFieldInfoPtr_2EF83B43314F8CD03190EEE30ECCF048DA37791237F27C62A579F23EACE9FD70;

	// Token: 0x040026BD RID: 9917
	private static readonly IntPtr NativeFieldInfoPtr_3505B8A2248AC03FE41ACADF8F29294572BBADEE1DD2E1A45D025766681C012C;

	// Token: 0x040026BE RID: 9918
	private static readonly IntPtr NativeFieldInfoPtr_356A582FCE68ACAE8FC944F7B4F0C0DA2BFF4A90D3767C75905F3EDE2E4E66CF;

	// Token: 0x040026BF RID: 9919
	private static readonly IntPtr NativeFieldInfoPtr_3981C8DFF7DC0FD5962B5FB863DD1A0D4119D320706BFF88FD6F636AC6B93AFF;

	// Token: 0x040026C0 RID: 9920
	private static readonly IntPtr NativeFieldInfoPtr_684312AFB7719E57993D2826FFBAF7EA965614F20F91D999FB19B01E21AA62E6;

	// Token: 0x040026C1 RID: 9921
	private static readonly IntPtr NativeFieldInfoPtr_6C8F647E1FCD63826D12272FF0930E9C16F1FFEF719948703A4C0F3B90052885;

	// Token: 0x040026C2 RID: 9922
	private static readonly IntPtr NativeFieldInfoPtr_8109EF063456779751E8A4AEE94A0BE9AE32827B6EB153ABD7F40057FF2C9CE3;

	// Token: 0x040026C3 RID: 9923
	private static readonly IntPtr NativeFieldInfoPtr_9001C3EDE1D7E939C07996B84F82F7CBE59A7266C1FC2735E959E3C8609602E8;

	// Token: 0x040026C4 RID: 9924
	private static readonly IntPtr NativeFieldInfoPtr_9F58F1261D211553DE8FBC1AFA477C84EA3974B9BFF38223D771D0CDA787E15A;

	// Token: 0x040026C5 RID: 9925
	private static readonly IntPtr NativeFieldInfoPtr_B849624EC20707184A433E21DAAC963906D4B261A19BD8F139F0E269E59E308C;

	// Token: 0x040026C6 RID: 9926
	private static readonly IntPtr NativeFieldInfoPtr_BB6BB42AC5453BD8AA992CCB8929F1CB7D4E112E3FC56E57D711E106D1F72859;

	// Token: 0x040026C7 RID: 9927
	private static readonly IntPtr NativeFieldInfoPtr_DFA7289CF8D8029ACEE90F30530C6926950E8DD20285772458F271AFD015BAD5;

	// Token: 0x040026C8 RID: 9928
	private static readonly IntPtr NativeFieldInfoPtr_E478CC6C0579E2198C99BFDE0ABAADC66644AF69312CB9D6E94E2D4E3559482A;

	// Token: 0x040026C9 RID: 9929
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x0200035F RID: 863
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=6")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_6
	{
		// Token: 0x06003224 RID: 12836 RVA: 0x000FE7F6 File Offset: 0x000FC9F6
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_6()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=6");
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x000FE80C File Offset: 0x000FCA0C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_6>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000360 RID: 864
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=9")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_9
	{
		// Token: 0x06003226 RID: 12838 RVA: 0x000FE81E File Offset: 0x000FCA1E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_9()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=9");
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x000FE834 File Offset: 0x000FCA34
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_9>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000361 RID: 865
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=10")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_10
	{
		// Token: 0x06003228 RID: 12840 RVA: 0x000FE846 File Offset: 0x000FCA46
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_10()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=10");
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x000FE85C File Offset: 0x000FCA5C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_10>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000362 RID: 866
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=12")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_12
	{
		// Token: 0x0600322A RID: 12842 RVA: 0x000FE86E File Offset: 0x000FCA6E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_12()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=12");
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x000FE884 File Offset: 0x000FCA84
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_12>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000363 RID: 867
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=14")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_14
	{
		// Token: 0x0600322C RID: 12844 RVA: 0x000FE896 File Offset: 0x000FCA96
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_14()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=14");
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x000FE8AC File Offset: 0x000FCAAC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000364 RID: 868
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=32")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_32
	{
		// Token: 0x0600322E RID: 12846 RVA: 0x000FE8BE File Offset: 0x000FCABE
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_32()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=32");
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x000FE8D4 File Offset: 0x000FCAD4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000365 RID: 869
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=44")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_44
	{
		// Token: 0x06003230 RID: 12848 RVA: 0x000FE8E6 File Offset: 0x000FCAE6
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_44()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=44");
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x000FE8FC File Offset: 0x000FCAFC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_44>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000366 RID: 870
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=128")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_128
	{
		// Token: 0x06003232 RID: 12850 RVA: 0x000FE90E File Offset: 0x000FCB0E
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_128()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=128");
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000FE924 File Offset: 0x000FCB24
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000367 RID: 871
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=256")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_256
	{
		// Token: 0x06003234 RID: 12852 RVA: 0x000FE936 File Offset: 0x000FCB36
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_256()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=256");
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x000FE94C File Offset: 0x000FCB4C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_256>.NativeClassPtr, ref this));
		}
	}
}
