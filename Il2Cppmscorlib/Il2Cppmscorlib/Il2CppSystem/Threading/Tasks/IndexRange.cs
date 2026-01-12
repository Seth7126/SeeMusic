using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D8 RID: 728
	public sealed class IndexRange : ValueType
	{
		// Token: 0x06002369 RID: 9065 RVA: 0x000CB958 File Offset: 0x000C9B58
		// Note: this type is marked as 'beforefieldinit'.
		static IndexRange()
		{
			Il2CppClassPointerStore<IndexRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "IndexRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexRange>.NativeClassPtr);
			IndexRange.NativeFieldInfoPtr__nFromInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexRange>.NativeClassPtr, "_nFromInclusive");
			IndexRange.NativeFieldInfoPtr__nToExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexRange>.NativeClassPtr, "_nToExclusive");
			IndexRange.NativeFieldInfoPtr__nSharedCurrentIndexOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexRange>.NativeClassPtr, "_nSharedCurrentIndexOffset");
			IndexRange.NativeFieldInfoPtr__bRangeFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexRange>.NativeClassPtr, "_bRangeFinished");
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x00007B0B File Offset: 0x00005D0B
		public IndexRange(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000CB9D8 File Offset: 0x000C9BD8
		public IndexRange()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexRange>.NativeClassPtr))
		{
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x000CB9EC File Offset: 0x000C9BEC
		// (set) Token: 0x0600236D RID: 9069 RVA: 0x000CBA14 File Offset: 0x000C9C14
		public unsafe long _nFromInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nFromInclusive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nFromInclusive)) = value;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x0600236E RID: 9070 RVA: 0x000CBA38 File Offset: 0x000C9C38
		// (set) Token: 0x0600236F RID: 9071 RVA: 0x000CBA60 File Offset: 0x000C9C60
		public unsafe long _nToExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nToExclusive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nToExclusive)) = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x000CBA84 File Offset: 0x000C9C84
		// (set) Token: 0x06002371 RID: 9073 RVA: 0x000CBAB8 File Offset: 0x000C9CB8
		public unsafe Box<long> _nSharedCurrentIndexOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nSharedCurrentIndexOffset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Box<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__nSharedCurrentIndexOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x000CBAE0 File Offset: 0x000C9CE0
		// (set) Token: 0x06002373 RID: 9075 RVA: 0x000CBB08 File Offset: 0x000C9D08
		public unsafe int _bRangeFinished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__bRangeFinished);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexRange.NativeFieldInfoPtr__bRangeFinished)) = value;
			}
		}

		// Token: 0x040020C7 RID: 8391
		private static readonly IntPtr NativeFieldInfoPtr__nFromInclusive;

		// Token: 0x040020C8 RID: 8392
		private static readonly IntPtr NativeFieldInfoPtr__nToExclusive;

		// Token: 0x040020C9 RID: 8393
		private static readonly IntPtr NativeFieldInfoPtr__nSharedCurrentIndexOffset;

		// Token: 0x040020CA RID: 8394
		private static readonly IntPtr NativeFieldInfoPtr__bRangeFinished;
	}
}
