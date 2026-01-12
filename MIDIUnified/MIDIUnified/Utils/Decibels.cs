using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000C9 RID: 201
	public class Decibels : Object
	{
		// Token: 0x06000F8F RID: 3983 RVA: 0x00046630 File Offset: 0x00044830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953523, XrefRangeEnd = 953527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double LinearToDecibels(double lin)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decibels.NativeMethodInfoPtr_LinearToDecibels_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00046684 File Offset: 0x00044884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953527, XrefRangeEnd = 953531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double DecibelsToLinear(double dB)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dB;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decibels.NativeMethodInfoPtr_DecibelsToLinear_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000466D8 File Offset: 0x000448D8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decibels()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Decibels>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decibels.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00046724 File Offset: 0x00044924
		// Note: this type is marked as 'beforefieldinit'.
		static Decibels()
		{
			Il2CppClassPointerStore<Decibels>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "Decibels");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decibels>.NativeClassPtr);
			Decibels.NativeFieldInfoPtr_LOG_2_DB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decibels>.NativeClassPtr, "LOG_2_DB");
			Decibels.NativeFieldInfoPtr_DB_2_LOG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decibels>.NativeClassPtr, "DB_2_LOG");
			Decibels.NativeMethodInfoPtr_LinearToDecibels_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decibels>.NativeClassPtr, 100664902);
			Decibels.NativeMethodInfoPtr_DecibelsToLinear_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decibels>.NativeClassPtr, 100664903);
			Decibels.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decibels>.NativeClassPtr, 100664904);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000024BB File Offset: 0x000006BB
		public Decibels(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x000467B8 File Offset: 0x000449B8
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x000467D6 File Offset: 0x000449D6
		public unsafe static double LOG_2_DB
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Decibels.NativeFieldInfoPtr_LOG_2_DB, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decibels.NativeFieldInfoPtr_LOG_2_DB, (void*)(&value));
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x000467E8 File Offset: 0x000449E8
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x00046806 File Offset: 0x00044A06
		public unsafe static double DB_2_LOG
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Decibels.NativeFieldInfoPtr_DB_2_LOG, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decibels.NativeFieldInfoPtr_DB_2_LOG, (void*)(&value));
			}
		}

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeFieldInfoPtr_LOG_2_DB;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeFieldInfoPtr_DB_2_LOG;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeMethodInfoPtr_LinearToDecibels_Public_Static_Double_Double_0;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr_DecibelsToLinear_Public_Static_Double_Double_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
