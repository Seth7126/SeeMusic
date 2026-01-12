using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000037 RID: 55
	public class ReadContentAsBinaryHelper : Object
	{
		// Token: 0x0600035E RID: 862 RVA: 0x00012FC4 File Offset: 0x000111C4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 494910, RefRangeEnd = 494917, XrefRangeStart = 494908, XrefRangeEnd = 494910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Finish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadContentAsBinaryHelper.NativeMethodInfoPtr_Finish_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00013008 File Offset: 0x00011208
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadContentAsBinaryHelper.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0001304C File Offset: 0x0001124C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494917, XrefRangeEnd = 494918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moveIfOnContentNode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadContentAsBinaryHelper.NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000130B0 File Offset: 0x000112B0
		// Note: this type is marked as 'beforefieldinit'.
		static ReadContentAsBinaryHelper()
		{
			Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "ReadContentAsBinaryHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr);
			ReadContentAsBinaryHelper.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, "reader");
			ReadContentAsBinaryHelper.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, "state");
			ReadContentAsBinaryHelper.NativeFieldInfoPtr_valueOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, "valueOffset");
			ReadContentAsBinaryHelper.NativeFieldInfoPtr_isEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, "isEnd");
			ReadContentAsBinaryHelper.NativeMethodInfoPtr_Finish_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, 100663711);
			ReadContentAsBinaryHelper.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, 100663712);
			ReadContentAsBinaryHelper.NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadContentAsBinaryHelper>.NativeClassPtr, 100663713);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000021EC File Offset: 0x000003EC
		public ReadContentAsBinaryHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0001316C File Offset: 0x0001136C
		// (set) Token: 0x06000364 RID: 868 RVA: 0x000131A0 File Offset: 0x000113A0
		public unsafe XmlReader reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000131C8 File Offset: 0x000113C8
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000131F0 File Offset: 0x000113F0
		public unsafe ReadContentAsBinaryHelper.State state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00013214 File Offset: 0x00011414
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0001323C File Offset: 0x0001143C
		public unsafe int valueOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_valueOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_valueOffset)) = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00013260 File Offset: 0x00011460
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00013288 File Offset: 0x00011488
		public unsafe bool isEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_isEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadContentAsBinaryHelper.NativeFieldInfoPtr_isEnd)) = value;
			}
		}

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_reader;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeFieldInfoPtr_valueOffset;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeFieldInfoPtr_isEnd;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_Finish_Internal_Void_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0;

		// Token: 0x02000038 RID: 56
		public enum State
		{
			// Token: 0x040002C2 RID: 706
			None,
			// Token: 0x040002C3 RID: 707
			InReadContent,
			// Token: 0x040002C4 RID: 708
			InReadElementContent
		}
	}
}
