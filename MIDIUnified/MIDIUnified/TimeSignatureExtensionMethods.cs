using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000097 RID: 151
	public static class TimeSignatureExtensionMethods : Object
	{
		// Token: 0x06000DED RID: 3565 RVA: 0x0003F578 File Offset: 0x0003D778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951198, XrefRangeEnd = 951208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Name(this TimeSignatureEnum timeSignature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSignature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureExtensionMethods.NativeMethodInfoPtr_Name_Public_Static_String_TimeSignatureEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0003F5C8 File Offset: 0x0003D7C8
		[CallerCount(0)]
		public unsafe static int BeatsPerMeasure(this TimeSignatureEnum timeSignature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSignature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureExtensionMethods.NativeMethodInfoPtr_BeatsPerMeasure_Public_Static_Int32_TimeSignatureEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0003F61C File Offset: 0x0003D81C
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSignatureExtensionMethods()
		{
			Il2CppClassPointerStore<TimeSignatureExtensionMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "TimeSignatureExtensionMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSignatureExtensionMethods>.NativeClassPtr);
			TimeSignatureExtensionMethods.NativeFieldInfoPtr_TimeSignatureNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSignatureExtensionMethods>.NativeClassPtr, "TimeSignatureNames");
			TimeSignatureExtensionMethods.NativeMethodInfoPtr_Name_Public_Static_String_TimeSignatureEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureExtensionMethods>.NativeClassPtr, 100664720);
			TimeSignatureExtensionMethods.NativeMethodInfoPtr_BeatsPerMeasure_Public_Static_Int32_TimeSignatureEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureExtensionMethods>.NativeClassPtr, 100664721);
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000024BB File Offset: 0x000006BB
		public TimeSignatureExtensionMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0003F688 File Offset: 0x0003D888
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0003F6B3 File Offset: 0x0003D8B3
		public unsafe static Il2CppStringArray TimeSignatureNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeSignatureExtensionMethods.NativeFieldInfoPtr_TimeSignatureNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSignatureExtensionMethods.NativeFieldInfoPtr_TimeSignatureNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeFieldInfoPtr_TimeSignatureNames;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_Name_Public_Static_String_TimeSignatureEnum_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_BeatsPerMeasure_Public_Static_Int32_TimeSignatureEnum_0;
	}
}
