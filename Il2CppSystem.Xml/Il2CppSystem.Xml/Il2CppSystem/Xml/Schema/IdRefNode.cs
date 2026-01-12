using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000252 RID: 594
	public class IdRefNode : Object
	{
		// Token: 0x06002CC9 RID: 11465 RVA: 0x000EF7F4 File Offset: 0x000ED9F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 548182, RefRangeEnd = 548185, XrefRangeStart = 548179, XrefRangeEnd = 548182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdRefNode(IdRefNode next, string id, int lineNo, int linePos)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(next);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdRefNode.NativeMethodInfoPtr__ctor_Internal_Void_IdRefNode_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000EF894 File Offset: 0x000EDA94
		// Note: this type is marked as 'beforefieldinit'.
		static IdRefNode()
		{
			Il2CppClassPointerStore<IdRefNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "IdRefNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr);
			IdRefNode.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr, "Id");
			IdRefNode.NativeFieldInfoPtr_LineNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr, "LineNo");
			IdRefNode.NativeFieldInfoPtr_LinePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr, "LinePos");
			IdRefNode.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr, "Next");
			IdRefNode.NativeMethodInfoPtr__ctor_Internal_Void_IdRefNode_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdRefNode>.NativeClassPtr, 100669190);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000021EC File Offset: 0x000003EC
		public IdRefNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06002CCC RID: 11468 RVA: 0x000EF928 File Offset: 0x000EDB28
		// (set) Token: 0x06002CCD RID: 11469 RVA: 0x000EF951 File Offset: 0x000EDB51
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x000EF978 File Offset: 0x000EDB78
		// (set) Token: 0x06002CCF RID: 11471 RVA: 0x000EF9A0 File Offset: 0x000EDBA0
		public unsafe int LineNo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_LineNo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_LineNo)) = value;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06002CD0 RID: 11472 RVA: 0x000EF9C4 File Offset: 0x000EDBC4
		// (set) Token: 0x06002CD1 RID: 11473 RVA: 0x000EF9EC File Offset: 0x000EDBEC
		public unsafe int LinePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_LinePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_LinePos)) = value;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06002CD2 RID: 11474 RVA: 0x000EFA10 File Offset: 0x000EDC10
		// (set) Token: 0x06002CD3 RID: 11475 RVA: 0x000EFA44 File Offset: 0x000EDC44
		public unsafe IdRefNode Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdRefNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdRefNode.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022F1 RID: 8945
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x040022F2 RID: 8946
		private static readonly IntPtr NativeFieldInfoPtr_LineNo;

		// Token: 0x040022F3 RID: 8947
		private static readonly IntPtr NativeFieldInfoPtr_LinePos;

		// Token: 0x040022F4 RID: 8948
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040022F5 RID: 8949
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IdRefNode_String_Int32_Int32_0;
	}
}
