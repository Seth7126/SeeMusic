using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000017 RID: 23
	public sealed class Inserter : ValueType
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00008270 File Offset: 0x00006470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Inserter(XContainer parent, XNode anchor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Inserter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anchor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr__ctor_Public_Void_XContainer_XNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000082F0 File Offset: 0x000064F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154754, RefRangeEnd = 1154755, XrefRangeStart = 1154735, XrefRangeEnd = 1154754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Object content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr_Add_Public_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008350 File Offset: 0x00006550
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154780, RefRangeEnd = 1154781, XrefRangeStart = 1154755, XrefRangeEnd = 1154780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddContent(Object content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr_AddContent_Private_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000083B0 File Offset: 0x000065B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154781, XrefRangeEnd = 1154797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNode(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr_AddNode_Private_Void_XNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00008410 File Offset: 0x00006610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154797, XrefRangeEnd = 1154800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr_AddString_Private_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008470 File Offset: 0x00006670
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1154822, RefRangeEnd = 1154827, XrefRangeStart = 1154800, XrefRangeEnd = 1154822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertNode(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Inserter.NativeMethodInfoPtr_InsertNode_Private_Void_XNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000084D0 File Offset: 0x000066D0
		// Note: this type is marked as 'beforefieldinit'.
		static Inserter()
		{
			Il2CppClassPointerStore<Inserter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "Inserter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Inserter>.NativeClassPtr);
			Inserter.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Inserter>.NativeClassPtr, "_parent");
			Inserter.NativeFieldInfoPtr__previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Inserter>.NativeClassPtr, "_previous");
			Inserter.NativeFieldInfoPtr__text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Inserter>.NativeClassPtr, "_text");
			Inserter.NativeMethodInfoPtr__ctor_Public_Void_XContainer_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663448);
			Inserter.NativeMethodInfoPtr_Add_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663449);
			Inserter.NativeMethodInfoPtr_AddContent_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663450);
			Inserter.NativeMethodInfoPtr_AddNode_Private_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663451);
			Inserter.NativeMethodInfoPtr_AddString_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663452);
			Inserter.NativeMethodInfoPtr_InsertNode_Private_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Inserter>.NativeClassPtr, 100663453);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000080D2 File Offset: 0x000062D2
		public Inserter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000085B4 File Offset: 0x000067B4
		public Inserter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Inserter>.NativeClassPtr))
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000085C8 File Offset: 0x000067C8
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000085FC File Offset: 0x000067FC
		public unsafe XContainer _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XContainer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00008624 File Offset: 0x00006824
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00008658 File Offset: 0x00006858
		public unsafe XNode _previous
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__previous);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__previous), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00008680 File Offset: 0x00006880
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000086A9 File Offset: 0x000068A9
		public unsafe string _text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Inserter.NativeFieldInfoPtr__text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr__previous;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr__text;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XContainer_XNode_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Object_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_AddContent_Private_Void_Object_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_AddNode_Private_Void_XNode_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_AddString_Private_Void_String_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_InsertNode_Private_Void_XNode_0;
	}
}
