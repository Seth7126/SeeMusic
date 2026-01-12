using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004B9 RID: 1209
	[Serializable]
	public sealed class MemberHolder : Object
	{
		// Token: 0x06003A6F RID: 14959 RVA: 0x0014296C File Offset: 0x00140B6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1326912, RefRangeEnd = 1326913, XrefRangeStart = 1326909, XrefRangeEnd = 1326912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberHolder(Type type, StreamingContext ctx)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberHolder.NativeMethodInfoPtr__ctor_Internal_Void_Type_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x001429EC File Offset: 0x00140BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberHolder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x00142A3C File Offset: 0x00140C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326913, XrefRangeEnd = 1326915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberHolder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x00142AA4 File Offset: 0x00140CA4
		// Note: this type is marked as 'beforefieldinit'.
		static MemberHolder()
		{
			Il2CppClassPointerStore<MemberHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "MemberHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr);
			MemberHolder.NativeFieldInfoPtr__memberType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr, "_memberType");
			MemberHolder.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr, "_context");
			MemberHolder.NativeMethodInfoPtr__ctor_Internal_Void_Type_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr, 100671378);
			MemberHolder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr, 100671379);
			MemberHolder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberHolder>.NativeClassPtr, 100671380);
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x0000215C File Offset: 0x0000035C
		public MemberHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06003A74 RID: 14964 RVA: 0x00142B38 File Offset: 0x00140D38
		// (set) Token: 0x06003A75 RID: 14965 RVA: 0x00142B6C File Offset: 0x00140D6C
		public unsafe Type _memberType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberHolder.NativeFieldInfoPtr__memberType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberHolder.NativeFieldInfoPtr__memberType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003A76 RID: 14966 RVA: 0x00142B94 File Offset: 0x00140D94
		// (set) Token: 0x06003A77 RID: 14967 RVA: 0x00142BC6 File Offset: 0x00140DC6
		public StreamingContext _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberHolder.NativeFieldInfoPtr__context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberHolder.NativeFieldInfoPtr__context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040031B6 RID: 12726
		private static readonly IntPtr NativeFieldInfoPtr__memberType;

		// Token: 0x040031B7 RID: 12727
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x040031B8 RID: 12728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_StreamingContext_0;

		// Token: 0x040031B9 RID: 12729
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040031BA RID: 12730
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;
	}
}
