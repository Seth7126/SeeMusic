using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Sockets;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000240 RID: 576
	public sealed class SettingsSectionInternal : Object
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000AD17C File Offset: 0x000AB37C
		public unsafe static SettingsSectionInternal Section
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602241, XrefRangeEnd = 602245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingsSectionInternal.NativeMethodInfoPtr_get_Section_Internal_Static_get_SettingsSectionInternal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SettingsSectionInternal>(intPtr3) : null;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000AD1C4 File Offset: 0x000AB3C4
		public unsafe bool Ipv6Enabled
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingsSectionInternal.NativeMethodInfoPtr_get_Ipv6Enabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000AD214 File Offset: 0x000AB414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602245, XrefRangeEnd = 602246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SettingsSectionInternal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingsSectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000AD260 File Offset: 0x000AB460
		// Note: this type is marked as 'beforefieldinit'.
		static SettingsSectionInternal()
		{
			Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "SettingsSectionInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr);
			SettingsSectionInternal.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, "instance");
			SettingsSectionInternal.NativeFieldInfoPtr_HttpListenerUnescapeRequestUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, "HttpListenerUnescapeRequestUrl");
			SettingsSectionInternal.NativeFieldInfoPtr_IPProtectionLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, "IPProtectionLevel");
			SettingsSectionInternal.NativeMethodInfoPtr_get_Section_Internal_Static_get_SettingsSectionInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, 100667412);
			SettingsSectionInternal.NativeMethodInfoPtr_get_Ipv6Enabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, 100667413);
			SettingsSectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingsSectionInternal>.NativeClassPtr, 100667414);
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0000257C File Offset: 0x0000077C
		public SettingsSectionInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x000AD308 File Offset: 0x000AB508
		// (set) Token: 0x060022D5 RID: 8917 RVA: 0x000AD333 File Offset: 0x000AB533
		public unsafe static SettingsSectionInternal instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SettingsSectionInternal.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SettingsSectionInternal>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SettingsSectionInternal.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x000AD348 File Offset: 0x000AB548
		// (set) Token: 0x060022D7 RID: 8919 RVA: 0x000AD370 File Offset: 0x000AB570
		public unsafe bool HttpListenerUnescapeRequestUrl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingsSectionInternal.NativeFieldInfoPtr_HttpListenerUnescapeRequestUrl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingsSectionInternal.NativeFieldInfoPtr_HttpListenerUnescapeRequestUrl)) = value;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060022D8 RID: 8920 RVA: 0x000AD394 File Offset: 0x000AB594
		// (set) Token: 0x060022D9 RID: 8921 RVA: 0x000AD3BC File Offset: 0x000AB5BC
		public unsafe IPProtectionLevel IPProtectionLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingsSectionInternal.NativeFieldInfoPtr_IPProtectionLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingsSectionInternal.NativeFieldInfoPtr_IPProtectionLevel)) = value;
			}
		}

		// Token: 0x04001B22 RID: 6946
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04001B23 RID: 6947
		private static readonly IntPtr NativeFieldInfoPtr_HttpListenerUnescapeRequestUrl;

		// Token: 0x04001B24 RID: 6948
		private static readonly IntPtr NativeFieldInfoPtr_IPProtectionLevel;

		// Token: 0x04001B25 RID: 6949
		private static readonly IntPtr NativeMethodInfoPtr_get_Section_Internal_Static_get_SettingsSectionInternal_0;

		// Token: 0x04001B26 RID: 6950
		private static readonly IntPtr NativeMethodInfoPtr_get_Ipv6Enabled_Internal_get_Boolean_0;

		// Token: 0x04001B27 RID: 6951
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
