using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000C8 RID: 200
	[Serializable]
	public sealed class AttributeUsageAttribute : Attribute
	{
		// Token: 0x06000875 RID: 2165 RVA: 0x00032D20 File Offset: 0x00030F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1218911, XrefRangeEnd = 1218912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttributeUsageAttribute(AttributeTargets validOn)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref validOn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_AttributeTargets_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x00032D80 File Offset: 0x00030F80
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x00032DD0 File Offset: 0x00030FD0
		public unsafe bool AllowMultiple
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeUsageAttribute.NativeMethodInfoPtr_get_AllowMultiple_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeUsageAttribute.NativeMethodInfoPtr_set_AllowMultiple_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x00032E24 File Offset: 0x00031024
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x00032E74 File Offset: 0x00031074
		public unsafe bool Inherited
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeUsageAttribute.NativeMethodInfoPtr_get_Inherited_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeUsageAttribute.NativeMethodInfoPtr_set_Inherited_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00032EC8 File Offset: 0x000310C8
		// Note: this type is marked as 'beforefieldinit'.
		static AttributeUsageAttribute()
		{
			Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AttributeUsageAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr);
			AttributeUsageAttribute.NativeFieldInfoPtr__attributeTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, "_attributeTarget");
			AttributeUsageAttribute.NativeFieldInfoPtr__allowMultiple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, "_allowMultiple");
			AttributeUsageAttribute.NativeFieldInfoPtr__inherited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, "_inherited");
			AttributeUsageAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, "Default");
			AttributeUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_AttributeTargets_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, 100664426);
			AttributeUsageAttribute.NativeMethodInfoPtr_get_AllowMultiple_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, 100664427);
			AttributeUsageAttribute.NativeMethodInfoPtr_set_AllowMultiple_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, 100664428);
			AttributeUsageAttribute.NativeMethodInfoPtr_get_Inherited_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, 100664429);
			AttributeUsageAttribute.NativeMethodInfoPtr_set_Inherited_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeUsageAttribute>.NativeClassPtr, 100664430);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AttributeUsageAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x00032FAC File Offset: 0x000311AC
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x00032FD4 File Offset: 0x000311D4
		public unsafe AttributeTargets _attributeTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__attributeTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__attributeTarget)) = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x00032FF8 File Offset: 0x000311F8
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x00033020 File Offset: 0x00031220
		public unsafe bool _allowMultiple
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__allowMultiple);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__allowMultiple)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00033044 File Offset: 0x00031244
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0003306C File Offset: 0x0003126C
		public unsafe bool _inherited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__inherited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeUsageAttribute.NativeFieldInfoPtr__inherited)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00033090 File Offset: 0x00031290
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x000330BB File Offset: 0x000312BB
		public unsafe static AttributeUsageAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AttributeUsageAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AttributeUsageAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeFieldInfoPtr__attributeTarget;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeFieldInfoPtr__allowMultiple;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeFieldInfoPtr__inherited;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AttributeTargets_0;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowMultiple_Public_get_Boolean_0;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowMultiple_Public_set_Void_Boolean_0;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeMethodInfoPtr_get_Inherited_Public_get_Boolean_0;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeMethodInfoPtr_set_Inherited_Public_set_Void_Boolean_0;
	}
}
