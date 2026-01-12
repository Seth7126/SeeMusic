using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Util;

namespace Il2CppSystem
{
	// Token: 0x020001EA RID: 490
	public sealed class SharedStatics : Object
	{
		// Token: 0x06001818 RID: 6168 RVA: 0x00094B88 File Offset: 0x00092D88
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SharedStatics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedStatics.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x00094BD4 File Offset: 0x00092DD4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1280687, RefRangeEnd = 1280692, XrefRangeStart = 1280664, XrefRangeEnd = 1280687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Tokenizer.StringMaker GetSharedStringMaker()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedStatics.NativeMethodInfoPtr_GetSharedStringMaker_Public_Static_StringMaker_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tokenizer.StringMaker>(intPtr3) : null;
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x00094C1C File Offset: 0x00092E1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1280710, RefRangeEnd = 1280714, XrefRangeStart = 1280692, XrefRangeEnd = 1280710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseSharedStringMaker(ref Tokenizer.StringMaker maker)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(maker);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SharedStatics.NativeMethodInfoPtr_ReleaseSharedStringMaker_Public_Static_Void_byref_StringMaker_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				maker = ((intPtr4 == 0) ? null : new Tokenizer.StringMaker(intPtr4));
			}
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x00094C88 File Offset: 0x00092E88
		// Note: this type is marked as 'beforefieldinit'.
		static SharedStatics()
		{
			Il2CppClassPointerStore<SharedStatics>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SharedStatics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr);
			SharedStatics.NativeFieldInfoPtr__sharedStatics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr, "_sharedStatics");
			SharedStatics.NativeFieldInfoPtr__maker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr, "_maker");
			SharedStatics.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr, 100667131);
			SharedStatics.NativeMethodInfoPtr_GetSharedStringMaker_Public_Static_StringMaker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr, 100667132);
			SharedStatics.NativeMethodInfoPtr_ReleaseSharedStringMaker_Public_Static_Void_byref_StringMaker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedStatics>.NativeClassPtr, 100667133);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0000215C File Offset: 0x0000035C
		public SharedStatics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x00094D1C File Offset: 0x00092F1C
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x00094D47 File Offset: 0x00092F47
		public unsafe static SharedStatics _sharedStatics
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SharedStatics.NativeFieldInfoPtr__sharedStatics, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SharedStatics>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SharedStatics.NativeFieldInfoPtr__sharedStatics, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x00094D5C File Offset: 0x00092F5C
		// (set) Token: 0x06001820 RID: 6176 RVA: 0x00094D90 File Offset: 0x00092F90
		public unsafe Tokenizer.StringMaker _maker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedStatics.NativeFieldInfoPtr__maker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tokenizer.StringMaker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedStatics.NativeFieldInfoPtr__maker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001616 RID: 5654
		private static readonly IntPtr NativeFieldInfoPtr__sharedStatics;

		// Token: 0x04001617 RID: 5655
		private static readonly IntPtr NativeFieldInfoPtr__maker;

		// Token: 0x04001618 RID: 5656
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04001619 RID: 5657
		private static readonly IntPtr NativeMethodInfoPtr_GetSharedStringMaker_Public_Static_StringMaker_0;

		// Token: 0x0400161A RID: 5658
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseSharedStringMaker_Public_Static_Void_byref_StringMaker_0;
	}
}
