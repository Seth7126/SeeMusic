using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200015A RID: 346
	public class LocatedActiveAxis : ActiveAxis
	{
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x00098058 File Offset: 0x00096258
		public unsafe int Column
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocatedActiveAxis.NativeMethodInfoPtr_get_Column_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x000980A8 File Offset: 0x000962A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523340, XrefRangeEnd = 523342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocatedActiveAxis(Asttree astfield, KeySequence ks, int column)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(astfield);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ks);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref column;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocatedActiveAxis.NativeMethodInfoPtr__ctor_Internal_Void_Asttree_KeySequence_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00098138 File Offset: 0x00096338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523342, XrefRangeEnd = 523343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reactivate(KeySequence ks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocatedActiveAxis.NativeMethodInfoPtr_Reactivate_Internal_Void_KeySequence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00098194 File Offset: 0x00096394
		// Note: this type is marked as 'beforefieldinit'.
		static LocatedActiveAxis()
		{
			Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "LocatedActiveAxis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr);
			LocatedActiveAxis.NativeFieldInfoPtr_column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, "column");
			LocatedActiveAxis.NativeFieldInfoPtr_isMatched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, "isMatched");
			LocatedActiveAxis.NativeFieldInfoPtr_Ks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, "Ks");
			LocatedActiveAxis.NativeMethodInfoPtr_get_Column_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, 100667126);
			LocatedActiveAxis.NativeMethodInfoPtr__ctor_Internal_Void_Asttree_KeySequence_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, 100667127);
			LocatedActiveAxis.NativeMethodInfoPtr_Reactivate_Internal_Void_KeySequence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocatedActiveAxis>.NativeClassPtr, 100667128);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x0009823C File Offset: 0x0009643C
		public LocatedActiveAxis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x00098248 File Offset: 0x00096448
		// (set) Token: 0x06001B74 RID: 7028 RVA: 0x00098270 File Offset: 0x00096470
		public unsafe int column
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_column);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_column)) = value;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x00098294 File Offset: 0x00096494
		// (set) Token: 0x06001B76 RID: 7030 RVA: 0x000982BC File Offset: 0x000964BC
		public unsafe bool isMatched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_isMatched);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_isMatched)) = value;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x000982E0 File Offset: 0x000964E0
		// (set) Token: 0x06001B78 RID: 7032 RVA: 0x00098314 File Offset: 0x00096514
		public unsafe KeySequence Ks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_Ks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeySequence>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocatedActiveAxis.NativeFieldInfoPtr_Ks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400162B RID: 5675
		private static readonly IntPtr NativeFieldInfoPtr_column;

		// Token: 0x0400162C RID: 5676
		private static readonly IntPtr NativeFieldInfoPtr_isMatched;

		// Token: 0x0400162D RID: 5677
		private static readonly IntPtr NativeFieldInfoPtr_Ks;

		// Token: 0x0400162E RID: 5678
		private static readonly IntPtr NativeMethodInfoPtr_get_Column_Internal_get_Int32_0;

		// Token: 0x0400162F RID: 5679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Asttree_KeySequence_Int32_0;

		// Token: 0x04001630 RID: 5680
		private static readonly IntPtr NativeMethodInfoPtr_Reactivate_Internal_Void_KeySequence_0;
	}
}
