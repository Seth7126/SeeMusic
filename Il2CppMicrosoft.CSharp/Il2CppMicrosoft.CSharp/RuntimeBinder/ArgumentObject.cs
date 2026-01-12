using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000003 RID: 3
	public sealed class ArgumentObject : ValueType
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002100 File Offset: 0x00000300
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492950, XrefRangeEnd = 492952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArgumentObject(Object value, CSharpArgumentInfo info, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgumentObject.NativeMethodInfoPtr__ctor_Public_Void_Object_CSharpArgumentInfo_Type_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002198 File Offset: 0x00000398
		// Note: this type is marked as 'beforefieldinit'.
		static ArgumentObject()
		{
			Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "ArgumentObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr);
			ArgumentObject.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr, "Value");
			ArgumentObject.NativeFieldInfoPtr_Info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr, "Info");
			ArgumentObject.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr, "Type");
			ArgumentObject.NativeMethodInfoPtr__ctor_Public_Void_Object_CSharpArgumentInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr, 100663298);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002218 File Offset: 0x00000418
		public ArgumentObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002221 File Offset: 0x00000421
		public ArgumentObject()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArgumentObject>.NativeClassPtr))
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002268 File Offset: 0x00000468
		public unsafe Object Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022C4 File Offset: 0x000004C4
		public unsafe CSharpArgumentInfo Info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000022EC File Offset: 0x000004EC
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002320 File Offset: 0x00000520
		public unsafe Type Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgumentObject.NativeFieldInfoPtr_Type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_Info;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_CSharpArgumentInfo_Type_0;
	}
}
