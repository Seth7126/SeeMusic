using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002E7 RID: 743
	public sealed class ReflectPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06002AA6 RID: 10918 RVA: 0x000D5B38 File Offset: 0x000D3D38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611347, RefRangeEnd = 611349, XrefRangeStart = 611337, XrefRangeEnd = 611347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectPropertyDescriptor(Type componentClass, string name, Type type, Il2CppReferenceArray<Attribute> attributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000D5BE4 File Offset: 0x000D3DE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 611365, RefRangeEnd = 611366, XrefRangeStart = 611349, XrefRangeEnd = 611365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectPropertyDescriptor(Type componentClass, string name, Type type, PropertyInfo propInfo, MethodInfo getMethod, MethodInfo setMethod, Il2CppReferenceArray<Attribute> attrs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propInfo);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getMethod);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(setMethod);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_PropertyInfo_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000D5CD8 File Offset: 0x000D3ED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 611375, RefRangeEnd = 611376, XrefRangeStart = 611366, XrefRangeEnd = 611375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectPropertyDescriptor(Type componentClass, string name, Type type, Type receiverType, MethodInfo getMethod, MethodInfo setMethod, Il2CppReferenceArray<Attribute> attrs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(receiverType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getMethod);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(setMethod);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Type_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06002AA9 RID: 10921 RVA: 0x000D5DCC File Offset: 0x000D3FCC
		public unsafe Object AmbientValue
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 611396, RefRangeEnd = 611401, XrefRangeStart = 611376, XrefRangeEnd = 611396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_AmbientValue_Private_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002AAA RID: 10922 RVA: 0x000D5E24 File Offset: 0x000D4024
		public unsafe override Type ComponentType
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06002AAB RID: 10923 RVA: 0x000D5E7C File Offset: 0x000D407C
		public unsafe Object DefaultValue
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 611422, RefRangeEnd = 611432, XrefRangeStart = 611401, XrefRangeEnd = 611422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_DefaultValue_Private_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06002AAC RID: 10924 RVA: 0x000D5ED4 File Offset: 0x000D40D4
		public unsafe MethodInfo GetMethodValue
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 611469, RefRangeEnd = 611473, XrefRangeStart = 611432, XrefRangeEnd = 611469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_GetMethodValue_Private_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000D5F2C File Offset: 0x000D412C
		public unsafe bool IsExtender
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611473, XrefRangeEnd = 611477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_IsExtender_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06002AAE RID: 10926 RVA: 0x000D5F7C File Offset: 0x000D417C
		public unsafe override bool IsReadOnly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611477, XrefRangeEnd = 611482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x000D5FCC File Offset: 0x000D41CC
		public unsafe override Type PropertyType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x000D6024 File Offset: 0x000D4224
		public unsafe MethodInfo ResetMethodValue
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 611514, RefRangeEnd = 611522, XrefRangeStart = 611482, XrefRangeEnd = 611514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ResetMethodValue_Private_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x000D607C File Offset: 0x000D427C
		public unsafe MethodInfo SetMethodValue
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 611587, RefRangeEnd = 611592, XrefRangeStart = 611522, XrefRangeEnd = 611587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_SetMethodValue_Private_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x000D60D4 File Offset: 0x000D42D4
		public unsafe MethodInfo ShouldSerializeMethodValue
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 611624, RefRangeEnd = 611627, XrefRangeStart = 611592, XrefRangeEnd = 611624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ShouldSerializeMethodValue_Private_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000D612C File Offset: 0x000D432C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 611653, RefRangeEnd = 611654, XrefRangeStart = 611627, XrefRangeEnd = 611653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExtenderCanResetValue(IExtenderProvider provider, Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderCanResetValue_Internal_Boolean_IExtenderProvider_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000D61AC File Offset: 0x000D43AC
		[CallerCount(0)]
		public unsafe Type ExtenderGetReceiverType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetReceiverType_Internal_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000D6204 File Offset: 0x000D4404
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 611654, RefRangeEnd = 611665, XrefRangeStart = 611654, XrefRangeEnd = 611654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type ExtenderGetType(IExtenderProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetType_Internal_Type_IExtenderProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000D6274 File Offset: 0x000D4474
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 611667, RefRangeEnd = 611673, XrefRangeStart = 611665, XrefRangeEnd = 611667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ExtenderGetValue(IExtenderProvider provider, Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetValue_Internal_Object_IExtenderProvider_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000D62FC File Offset: 0x000D44FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 611725, RefRangeEnd = 611726, XrefRangeStart = 611673, XrefRangeEnd = 611725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExtenderResetValue(IExtenderProvider provider, Object component, PropertyDescriptor notifyDesc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(component);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notifyDesc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderResetValue_Internal_Void_IExtenderProvider_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000D6388 File Offset: 0x000D4588
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611763, RefRangeEnd = 611765, XrefRangeStart = 611726, XrefRangeEnd = 611763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExtenderSetValue(IExtenderProvider provider, Object component, Object value, PropertyDescriptor notifyDesc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(component);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notifyDesc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderSetValue_Internal_Void_IExtenderProvider_Object_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000D642C File Offset: 0x000D462C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 611780, RefRangeEnd = 611781, XrefRangeStart = 611765, XrefRangeEnd = 611780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExtenderShouldSerializeValue(IExtenderProvider provider, Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(component);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderShouldSerializeValue_Internal_Boolean_IExtenderProvider_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000D64AC File Offset: 0x000D46AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611781, XrefRangeEnd = 611803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanResetValue(Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000D6514 File Offset: 0x000D4714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611803, XrefRangeEnd = 611924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FillAttributes(IList attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_FillAttributes_Protected_Virtual_Void_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000D6570 File Offset: 0x000D4770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611924, XrefRangeEnd = 611931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetValue(Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000D65E0 File Offset: 0x000D47E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611931, XrefRangeEnd = 611938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnValueChanged(Object component, EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_Object_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000D6654 File Offset: 0x000D4854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611938, XrefRangeEnd = 611983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetValue(Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000D66B0 File Offset: 0x000D48B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611983, XrefRangeEnd = 612025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValue(Object component, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000D6724 File Offset: 0x000D4924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612025, XrefRangeEnd = 612034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ShouldSerializeValue(Object component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000D678C File Offset: 0x000D498C
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectPropertyDescriptor()
		{
			Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ReflectPropertyDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr);
			ReflectPropertyDescriptor.NativeFieldInfoPtr_argsNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "argsNone");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_noValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "noValue");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescCreateSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "PropDescCreateSwitch");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescUsageSwitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "PropDescUsageSwitch");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitDefaultValueQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitDefaultValueQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitGetQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitGetQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitSetQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitShouldSerializeQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitShouldSerializeQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitResetQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitResetQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitChangedQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitChangedQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitIPropChangedQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitIPropChangedQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitReadOnlyChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitReadOnlyChecked");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitAmbientValueQueried = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitAmbientValueQueried");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetOnDemand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "BitSetOnDemand");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "state");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_componentClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "componentClass");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "type");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "defaultValue");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_ambientValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "ambientValue");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_propInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "propInfo");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_getMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "getMethod");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_setMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "setMethod");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_shouldSerializeMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "shouldSerializeMethod");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_resetMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "resetMethod");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_realChangedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "realChangedEvent");
			ReflectPropertyDescriptor.NativeFieldInfoPtr_receiverType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, "receiverType");
			ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668421);
			ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_PropertyInfo_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668422);
			ReflectPropertyDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Type_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668423);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_AmbientValue_Private_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668424);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668425);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_DefaultValue_Private_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668426);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_GetMethodValue_Private_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668427);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_IsExtender_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668428);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668429);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668430);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ResetMethodValue_Private_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668431);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_SetMethodValue_Private_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668432);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_get_ShouldSerializeMethodValue_Private_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668433);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderCanResetValue_Internal_Boolean_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668434);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetReceiverType_Internal_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668435);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetType_Internal_Type_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668436);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderGetValue_Internal_Object_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668437);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderResetValue_Internal_Void_IExtenderProvider_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668438);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderSetValue_Internal_Void_IExtenderProvider_Object_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668439);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ExtenderShouldSerializeValue_Internal_Boolean_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668440);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668441);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_FillAttributes_Protected_Virtual_Void_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668442);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668443);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_Object_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668444);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668445);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668446);
			ReflectPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectPropertyDescriptor>.NativeClassPtr, 100668447);
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000C9768 File Offset: 0x000C7968
		public ReflectPropertyDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x000D6BE0 File Offset: 0x000D4DE0
		// (set) Token: 0x06002AC4 RID: 10948 RVA: 0x000D6C0B File Offset: 0x000D4E0B
		public unsafe static Il2CppReferenceArray<Type> argsNone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_argsNone, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_argsNone, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x000D6C20 File Offset: 0x000D4E20
		// (set) Token: 0x06002AC6 RID: 10950 RVA: 0x000D6C4B File Offset: 0x000D4E4B
		public unsafe static Object noValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_noValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_noValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x000D6C60 File Offset: 0x000D4E60
		// (set) Token: 0x06002AC8 RID: 10952 RVA: 0x000D6C8B File Offset: 0x000D4E8B
		public unsafe static TraceSwitch PropDescCreateSwitch
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescCreateSwitch, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TraceSwitch>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescCreateSwitch, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x000D6CA0 File Offset: 0x000D4EA0
		// (set) Token: 0x06002ACA RID: 10954 RVA: 0x000D6CCB File Offset: 0x000D4ECB
		public unsafe static TraceSwitch PropDescUsageSwitch
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescUsageSwitch, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TraceSwitch>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_PropDescUsageSwitch, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000D6CE0 File Offset: 0x000D4EE0
		// (set) Token: 0x06002ACC RID: 10956 RVA: 0x000D6CFE File Offset: 0x000D4EFE
		public unsafe static int BitDefaultValueQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitDefaultValueQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitDefaultValueQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002ACD RID: 10957 RVA: 0x000D6D10 File Offset: 0x000D4F10
		// (set) Token: 0x06002ACE RID: 10958 RVA: 0x000D6D2E File Offset: 0x000D4F2E
		public unsafe static int BitGetQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitGetQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitGetQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x000D6D40 File Offset: 0x000D4F40
		// (set) Token: 0x06002AD0 RID: 10960 RVA: 0x000D6D5E File Offset: 0x000D4F5E
		public unsafe static int BitSetQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06002AD1 RID: 10961 RVA: 0x000D6D70 File Offset: 0x000D4F70
		// (set) Token: 0x06002AD2 RID: 10962 RVA: 0x000D6D8E File Offset: 0x000D4F8E
		public unsafe static int BitShouldSerializeQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitShouldSerializeQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitShouldSerializeQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x000D6DA0 File Offset: 0x000D4FA0
		// (set) Token: 0x06002AD4 RID: 10964 RVA: 0x000D6DBE File Offset: 0x000D4FBE
		public unsafe static int BitResetQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitResetQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitResetQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x000D6DD0 File Offset: 0x000D4FD0
		// (set) Token: 0x06002AD6 RID: 10966 RVA: 0x000D6DEE File Offset: 0x000D4FEE
		public unsafe static int BitChangedQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitChangedQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitChangedQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000D6E00 File Offset: 0x000D5000
		// (set) Token: 0x06002AD8 RID: 10968 RVA: 0x000D6E1E File Offset: 0x000D501E
		public unsafe static int BitIPropChangedQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitIPropChangedQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitIPropChangedQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000D6E30 File Offset: 0x000D5030
		// (set) Token: 0x06002ADA RID: 10970 RVA: 0x000D6E4E File Offset: 0x000D504E
		public unsafe static int BitReadOnlyChecked
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitReadOnlyChecked, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitReadOnlyChecked, (void*)(&value));
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002ADB RID: 10971 RVA: 0x000D6E60 File Offset: 0x000D5060
		// (set) Token: 0x06002ADC RID: 10972 RVA: 0x000D6E7E File Offset: 0x000D507E
		public unsafe static int BitAmbientValueQueried
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitAmbientValueQueried, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitAmbientValueQueried, (void*)(&value));
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000D6E90 File Offset: 0x000D5090
		// (set) Token: 0x06002ADE RID: 10974 RVA: 0x000D6EAE File Offset: 0x000D50AE
		public unsafe static int BitSetOnDemand
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetOnDemand, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectPropertyDescriptor.NativeFieldInfoPtr_BitSetOnDemand, (void*)(&value));
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000D6EC0 File Offset: 0x000D50C0
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x000D6EE8 File Offset: 0x000D50E8
		public unsafe BitVector32 state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000D6F0C File Offset: 0x000D510C
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x000D6F40 File Offset: 0x000D5140
		public unsafe Type componentClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_componentClass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_componentClass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000D6F68 File Offset: 0x000D5168
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000D6F9C File Offset: 0x000D519C
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000D6FC4 File Offset: 0x000D51C4
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000D6FF8 File Offset: 0x000D51F8
		public unsafe Object defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_defaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x000D7020 File Offset: 0x000D5220
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x000D7054 File Offset: 0x000D5254
		public unsafe Object ambientValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_ambientValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_ambientValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x000D707C File Offset: 0x000D527C
		// (set) Token: 0x06002AEA RID: 10986 RVA: 0x000D70B0 File Offset: 0x000D52B0
		public unsafe PropertyInfo propInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_propInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_propInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000D70D8 File Offset: 0x000D52D8
		// (set) Token: 0x06002AEC RID: 10988 RVA: 0x000D710C File Offset: 0x000D530C
		public unsafe MethodInfo getMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_getMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_getMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x000D7134 File Offset: 0x000D5334
		// (set) Token: 0x06002AEE RID: 10990 RVA: 0x000D7168 File Offset: 0x000D5368
		public unsafe MethodInfo setMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_setMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_setMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06002AEF RID: 10991 RVA: 0x000D7190 File Offset: 0x000D5390
		// (set) Token: 0x06002AF0 RID: 10992 RVA: 0x000D71C4 File Offset: 0x000D53C4
		public unsafe MethodInfo shouldSerializeMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_shouldSerializeMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_shouldSerializeMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06002AF1 RID: 10993 RVA: 0x000D71EC File Offset: 0x000D53EC
		// (set) Token: 0x06002AF2 RID: 10994 RVA: 0x000D7220 File Offset: 0x000D5420
		public unsafe MethodInfo resetMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_resetMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_resetMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x000D7248 File Offset: 0x000D5448
		// (set) Token: 0x06002AF4 RID: 10996 RVA: 0x000D727C File Offset: 0x000D547C
		public unsafe EventDescriptor realChangedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_realChangedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_realChangedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x000D72A4 File Offset: 0x000D54A4
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x000D72D8 File Offset: 0x000D54D8
		public unsafe Type receiverType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_receiverType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectPropertyDescriptor.NativeFieldInfoPtr_receiverType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400217C RID: 8572
		private static readonly IntPtr NativeFieldInfoPtr_argsNone;

		// Token: 0x0400217D RID: 8573
		private static readonly IntPtr NativeFieldInfoPtr_noValue;

		// Token: 0x0400217E RID: 8574
		private static readonly IntPtr NativeFieldInfoPtr_PropDescCreateSwitch;

		// Token: 0x0400217F RID: 8575
		private static readonly IntPtr NativeFieldInfoPtr_PropDescUsageSwitch;

		// Token: 0x04002180 RID: 8576
		private static readonly IntPtr NativeFieldInfoPtr_BitDefaultValueQueried;

		// Token: 0x04002181 RID: 8577
		private static readonly IntPtr NativeFieldInfoPtr_BitGetQueried;

		// Token: 0x04002182 RID: 8578
		private static readonly IntPtr NativeFieldInfoPtr_BitSetQueried;

		// Token: 0x04002183 RID: 8579
		private static readonly IntPtr NativeFieldInfoPtr_BitShouldSerializeQueried;

		// Token: 0x04002184 RID: 8580
		private static readonly IntPtr NativeFieldInfoPtr_BitResetQueried;

		// Token: 0x04002185 RID: 8581
		private static readonly IntPtr NativeFieldInfoPtr_BitChangedQueried;

		// Token: 0x04002186 RID: 8582
		private static readonly IntPtr NativeFieldInfoPtr_BitIPropChangedQueried;

		// Token: 0x04002187 RID: 8583
		private static readonly IntPtr NativeFieldInfoPtr_BitReadOnlyChecked;

		// Token: 0x04002188 RID: 8584
		private static readonly IntPtr NativeFieldInfoPtr_BitAmbientValueQueried;

		// Token: 0x04002189 RID: 8585
		private static readonly IntPtr NativeFieldInfoPtr_BitSetOnDemand;

		// Token: 0x0400218A RID: 8586
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x0400218B RID: 8587
		private static readonly IntPtr NativeFieldInfoPtr_componentClass;

		// Token: 0x0400218C RID: 8588
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400218D RID: 8589
		private static readonly IntPtr NativeFieldInfoPtr_defaultValue;

		// Token: 0x0400218E RID: 8590
		private static readonly IntPtr NativeFieldInfoPtr_ambientValue;

		// Token: 0x0400218F RID: 8591
		private static readonly IntPtr NativeFieldInfoPtr_propInfo;

		// Token: 0x04002190 RID: 8592
		private static readonly IntPtr NativeFieldInfoPtr_getMethod;

		// Token: 0x04002191 RID: 8593
		private static readonly IntPtr NativeFieldInfoPtr_setMethod;

		// Token: 0x04002192 RID: 8594
		private static readonly IntPtr NativeFieldInfoPtr_shouldSerializeMethod;

		// Token: 0x04002193 RID: 8595
		private static readonly IntPtr NativeFieldInfoPtr_resetMethod;

		// Token: 0x04002194 RID: 8596
		private static readonly IntPtr NativeFieldInfoPtr_realChangedEvent;

		// Token: 0x04002195 RID: 8597
		private static readonly IntPtr NativeFieldInfoPtr_receiverType;

		// Token: 0x04002196 RID: 8598
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04002197 RID: 8599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_PropertyInfo_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04002198 RID: 8600
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_Type_Type_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04002199 RID: 8601
		private static readonly IntPtr NativeMethodInfoPtr_get_AmbientValue_Private_get_Object_0;

		// Token: 0x0400219A RID: 8602
		private static readonly IntPtr NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0;

		// Token: 0x0400219B RID: 8603
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Private_get_Object_0;

		// Token: 0x0400219C RID: 8604
		private static readonly IntPtr NativeMethodInfoPtr_get_GetMethodValue_Private_get_MethodInfo_0;

		// Token: 0x0400219D RID: 8605
		private static readonly IntPtr NativeMethodInfoPtr_get_IsExtender_Private_get_Boolean_0;

		// Token: 0x0400219E RID: 8606
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0;

		// Token: 0x0400219F RID: 8607
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0;

		// Token: 0x040021A0 RID: 8608
		private static readonly IntPtr NativeMethodInfoPtr_get_ResetMethodValue_Private_get_MethodInfo_0;

		// Token: 0x040021A1 RID: 8609
		private static readonly IntPtr NativeMethodInfoPtr_get_SetMethodValue_Private_get_MethodInfo_0;

		// Token: 0x040021A2 RID: 8610
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldSerializeMethodValue_Private_get_MethodInfo_0;

		// Token: 0x040021A3 RID: 8611
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderCanResetValue_Internal_Boolean_IExtenderProvider_Object_0;

		// Token: 0x040021A4 RID: 8612
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderGetReceiverType_Internal_Type_0;

		// Token: 0x040021A5 RID: 8613
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderGetType_Internal_Type_IExtenderProvider_0;

		// Token: 0x040021A6 RID: 8614
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderGetValue_Internal_Object_IExtenderProvider_Object_0;

		// Token: 0x040021A7 RID: 8615
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderResetValue_Internal_Void_IExtenderProvider_Object_PropertyDescriptor_0;

		// Token: 0x040021A8 RID: 8616
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderSetValue_Internal_Void_IExtenderProvider_Object_Object_PropertyDescriptor_0;

		// Token: 0x040021A9 RID: 8617
		private static readonly IntPtr NativeMethodInfoPtr_ExtenderShouldSerializeValue_Internal_Boolean_IExtenderProvider_Object_0;

		// Token: 0x040021AA RID: 8618
		private static readonly IntPtr NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0;

		// Token: 0x040021AB RID: 8619
		private static readonly IntPtr NativeMethodInfoPtr_FillAttributes_Protected_Virtual_Void_IList_0;

		// Token: 0x040021AC RID: 8620
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0;

		// Token: 0x040021AD RID: 8621
		private static readonly IntPtr NativeMethodInfoPtr_OnValueChanged_Protected_Virtual_Void_Object_EventArgs_0;

		// Token: 0x040021AE RID: 8622
		private static readonly IntPtr NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0;

		// Token: 0x040021AF RID: 8623
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0;

		// Token: 0x040021B0 RID: 8624
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0;
	}
}
