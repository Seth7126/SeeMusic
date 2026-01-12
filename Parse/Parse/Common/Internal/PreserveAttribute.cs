using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse.Common.Internal
{
	// Token: 0x02000104 RID: 260
	public class PreserveAttribute : Attribute
	{
		// Token: 0x060009B7 RID: 2487 RVA: 0x00033608 File Offset: 0x00031808
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PreserveAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00033654 File Offset: 0x00031854
		// Note: this type is marked as 'beforefieldinit'.
		static PreserveAttribute()
		{
			Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "PreserveAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr);
			PreserveAttribute.NativeFieldInfoPtr_AllMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr, "AllMembers");
			PreserveAttribute.NativeFieldInfoPtr_Conditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr, "Conditional");
			PreserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreserveAttribute>.NativeClassPtr, 100664466);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000047B0 File Offset: 0x000029B0
		public PreserveAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000336C0 File Offset: 0x000318C0
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000336E8 File Offset: 0x000318E8
		public unsafe bool AllMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreserveAttribute.NativeFieldInfoPtr_AllMembers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreserveAttribute.NativeFieldInfoPtr_AllMembers)) = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0003370C File Offset: 0x0003190C
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00033734 File Offset: 0x00031934
		public unsafe bool Conditional
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreserveAttribute.NativeFieldInfoPtr_Conditional);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreserveAttribute.NativeFieldInfoPtr_Conditional)) = value;
			}
		}

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeFieldInfoPtr_AllMembers;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeFieldInfoPtr_Conditional;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
