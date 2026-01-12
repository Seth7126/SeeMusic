using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000062 RID: 98
	public sealed class OperatorInfo : Object
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x00034448 File Offset: 0x00032648
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 694237, RefRangeEnd = 694245, XrefRangeStart = 694236, XrefRangeEnd = 694237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperatorInfo(Nodes type, int op, int pri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pri;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatorInfo.NativeMethodInfoPtr__ctor_Internal_Void_Nodes_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000344CC File Offset: 0x000326CC
		// Note: this type is marked as 'beforefieldinit'.
		static OperatorInfo()
		{
			Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "OperatorInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr);
			OperatorInfo.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr, "_type");
			OperatorInfo.NativeFieldInfoPtr__op = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr, "_op");
			OperatorInfo.NativeFieldInfoPtr__priority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr, "_priority");
			OperatorInfo.NativeMethodInfoPtr__ctor_Internal_Void_Nodes_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatorInfo>.NativeClassPtr, 100664675);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000022B0 File Offset: 0x000004B0
		public OperatorInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0003454C File Offset: 0x0003274C
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00034574 File Offset: 0x00032774
		public unsafe Nodes _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00034598 File Offset: 0x00032798
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x000345C0 File Offset: 0x000327C0
		public unsafe int _op
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__op);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__op)) = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x000345E4 File Offset: 0x000327E4
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0003460C File Offset: 0x0003280C
		public unsafe int _priority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__priority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatorInfo.NativeFieldInfoPtr__priority)) = value;
			}
		}

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeFieldInfoPtr__op;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeFieldInfoPtr__priority;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Nodes_Int32_Int32_0;
	}
}
