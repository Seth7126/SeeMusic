using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000542 RID: 1346
	public static class RuntimeInformation : Object
	{
		// Token: 0x060041ED RID: 16877 RVA: 0x0016544C File Offset: 0x0016364C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334546, XrefRangeEnd = 1334547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetRuntimeArchitecture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeInformation.NativeMethodInfoPtr_GetRuntimeArchitecture_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x00165488 File Offset: 0x00163688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334547, XrefRangeEnd = 1334548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetOSName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeInformation.NativeMethodInfoPtr_GetOSName_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x001654C4 File Offset: 0x001636C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1334722, RefRangeEnd = 1334724, XrefRangeStart = 1334548, XrefRangeEnd = 1334722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOSPlatform(OSPlatform osPlatform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(osPlatform));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeInformation.NativeMethodInfoPtr_IsOSPlatform_Public_Static_Boolean_OSPlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x00165524 File Offset: 0x00163724
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeInformation()
		{
			Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "RuntimeInformation");
			RuntimeInformation.NativeFieldInfoPtr__osArchitecture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, "_osArchitecture");
			RuntimeInformation.NativeFieldInfoPtr__processArchitecture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, "_processArchitecture");
			RuntimeInformation.NativeFieldInfoPtr__osPlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, "_osPlatform");
			RuntimeInformation.NativeMethodInfoPtr_GetRuntimeArchitecture_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, 100672068);
			RuntimeInformation.NativeMethodInfoPtr_GetOSName_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, 100672069);
			RuntimeInformation.NativeMethodInfoPtr_IsOSPlatform_Public_Static_Boolean_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeInformation>.NativeClassPtr, 100672070);
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeInformation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x001655C4 File Offset: 0x001637C4
		// (set) Token: 0x060041F3 RID: 16883 RVA: 0x001655E2 File Offset: 0x001637E2
		public unsafe static Architecture _osArchitecture
		{
			get
			{
				Architecture architecture;
				IL2CPP.il2cpp_field_static_get_value(RuntimeInformation.NativeFieldInfoPtr__osArchitecture, (void*)(&architecture));
				return architecture;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeInformation.NativeFieldInfoPtr__osArchitecture, (void*)(&value));
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x060041F4 RID: 16884 RVA: 0x001655F4 File Offset: 0x001637F4
		// (set) Token: 0x060041F5 RID: 16885 RVA: 0x00165612 File Offset: 0x00163812
		public unsafe static Architecture _processArchitecture
		{
			get
			{
				Architecture architecture;
				IL2CPP.il2cpp_field_static_get_value(RuntimeInformation.NativeFieldInfoPtr__processArchitecture, (void*)(&architecture));
				return architecture;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeInformation.NativeFieldInfoPtr__processArchitecture, (void*)(&value));
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x060041F6 RID: 16886 RVA: 0x00165624 File Offset: 0x00163824
		// (set) Token: 0x060041F7 RID: 16887 RVA: 0x00165667 File Offset: 0x00163867
		public unsafe static OSPlatform _osPlatform
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(RuntimeInformation.NativeFieldInfoPtr__osPlatform, intPtr);
				return new OSPlatform(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeInformation.NativeFieldInfoPtr__osPlatform, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x0400376E RID: 14190
		private static readonly IntPtr NativeFieldInfoPtr__osArchitecture;

		// Token: 0x0400376F RID: 14191
		private static readonly IntPtr NativeFieldInfoPtr__processArchitecture;

		// Token: 0x04003770 RID: 14192
		private static readonly IntPtr NativeFieldInfoPtr__osPlatform;

		// Token: 0x04003771 RID: 14193
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeArchitecture_Private_Static_String_0;

		// Token: 0x04003772 RID: 14194
		private static readonly IntPtr NativeMethodInfoPtr_GetOSName_Private_Static_String_0;

		// Token: 0x04003773 RID: 14195
		private static readonly IntPtr NativeMethodInfoPtr_IsOSPlatform_Public_Static_Boolean_OSPlatform_0;
	}
}
