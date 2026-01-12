using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Timers
{
	// Token: 0x020000D8 RID: 216
	public class TimersDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x00030F10 File Offset: 0x0002F110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570434, XrefRangeEnd = 570438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimersDescriptionAttribute(string description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimersDescriptionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00030F74 File Offset: 0x0002F174
		public unsafe override string Description
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570438, XrefRangeEnd = 570442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimersDescriptionAttribute.NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00030FCC File Offset: 0x0002F1CC
		// Note: this type is marked as 'beforefieldinit'.
		static TimersDescriptionAttribute()
		{
			Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Timers", "TimersDescriptionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr);
			TimersDescriptionAttribute.NativeFieldInfoPtr_replaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr, "replaced");
			TimersDescriptionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr, 100664429);
			TimersDescriptionAttribute.NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimersDescriptionAttribute>.NativeClassPtr, 100664430);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00031038 File Offset: 0x0002F238
		public TimersDescriptionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00031044 File Offset: 0x0002F244
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0003106C File Offset: 0x0002F26C
		public unsafe bool replaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimersDescriptionAttribute.NativeFieldInfoPtr_replaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimersDescriptionAttribute.NativeFieldInfoPtr_replaced)) = value;
			}
		}

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeFieldInfoPtr_replaced;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0;
	}
}
