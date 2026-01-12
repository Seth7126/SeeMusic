using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000270 RID: 624
	public sealed class LockHolder : ValueType
	{
		// Token: 0x06001E46 RID: 7750 RVA: 0x000B3988 File Offset: 0x000B1B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290305, XrefRangeEnd = 1290307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LockHolder Hold(Lock l)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockHolder.NativeMethodInfoPtr_Hold_Public_Static_LockHolder_Lock_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new LockHolder(intPtr);
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000B39DC File Offset: 0x000B1BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290307, XrefRangeEnd = 1290309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockHolder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000B3A24 File Offset: 0x000B1C24
		// Note: this type is marked as 'beforefieldinit'.
		static LockHolder()
		{
			Il2CppClassPointerStore<LockHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "LockHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockHolder>.NativeClassPtr);
			LockHolder.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockHolder>.NativeClassPtr, "_lock");
			LockHolder.NativeMethodInfoPtr_Hold_Public_Static_LockHolder_Lock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockHolder>.NativeClassPtr, 100667927);
			LockHolder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockHolder>.NativeClassPtr, 100667928);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00007B0B File Offset: 0x00005D0B
		public LockHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000B3A90 File Offset: 0x000B1C90
		public LockHolder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockHolder>.NativeClassPtr))
		{
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x000B3AA4 File Offset: 0x000B1CA4
		// (set) Token: 0x06001E4C RID: 7756 RVA: 0x000B3AD8 File Offset: 0x000B1CD8
		public unsafe Lock _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockHolder.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockHolder.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D6A RID: 7530
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x04001D6B RID: 7531
		private static readonly IntPtr NativeMethodInfoPtr_Hold_Public_Static_LockHolder_Lock_0;

		// Token: 0x04001D6C RID: 7532
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
