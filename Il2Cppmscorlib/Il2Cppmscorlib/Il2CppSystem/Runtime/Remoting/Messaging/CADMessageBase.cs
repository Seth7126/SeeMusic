using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000486 RID: 1158
	public class CADMessageBase : Object
	{
		// Token: 0x06003806 RID: 14342 RVA: 0x00136A84 File Offset: 0x00134C84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324609, RefRangeEnd = 1324611, XrefRangeStart = 1324601, XrefRangeEnd = 1324609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CADMessageBase(IMethodMessage msg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x00136AE8 File Offset: 0x00134CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324630, RefRangeEnd = 1324631, XrefRangeStart = 1324611, XrefRangeEnd = 1324630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodBase GetMethod()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_GetMethod_Internal_MethodBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x00136B40 File Offset: 0x00134D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324647, RefRangeEnd = 1324648, XrefRangeStart = 1324631, XrefRangeEnd = 1324647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Type> GetSignature(MethodBase methodBase, bool load)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methodBase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref load;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_GetSignature_Protected_Static_Il2CppReferenceArray_1_Type_MethodBase_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x00136BB4 File Offset: 0x00134DB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324706, RefRangeEnd = 1324708, XrefRangeStart = 1324648, XrefRangeEnd = 1324706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MarshalProperties(IDictionary dict, ref ArrayList args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dict);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_MarshalProperties_Internal_Static_Int32_IDictionary_byref_ArrayList_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			args = ((intPtr4 == 0) ? null : new ArrayList(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x00136C44 File Offset: 0x00134E44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324714, RefRangeEnd = 1324716, XrefRangeStart = 1324708, XrefRangeEnd = 1324714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnmarshalProperties(IDictionary dict, int count, ArrayList args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dict);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_UnmarshalProperties_Internal_Static_Void_IDictionary_Int32_ArrayList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x00136CBC File Offset: 0x00134EBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324733, RefRangeEnd = 1324735, XrefRangeStart = 1324716, XrefRangeEnd = 1324733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPossibleToIgnoreMarshal(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_IsPossibleToIgnoreMarshal_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x00136D14 File Offset: 0x00134F14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324749, RefRangeEnd = 1324750, XrefRangeStart = 1324735, XrefRangeEnd = 1324749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object MarshalArgument(Object arg, ref ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_MarshalArgument_Protected_Object_Object_byref_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			args = ((intPtr4 == 0) ? null : new ArrayList(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x00136DBC File Offset: 0x00134FBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324786, RefRangeEnd = 1324788, XrefRangeStart = 1324750, XrefRangeEnd = 1324786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object UnmarshalArgument(Object arg, ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_UnmarshalArgument_Protected_Object_Object_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x00136E44 File Offset: 0x00135044
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324794, RefRangeEnd = 1324796, XrefRangeStart = 1324788, XrefRangeEnd = 1324794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> MarshalArguments(Il2CppReferenceArray<Object> arguments, ref ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_MarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_byref_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			args = ((intPtr4 == 0) ? null : new ArrayList(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr5) : null;
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x00136EEC File Offset: 0x001350EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324802, RefRangeEnd = 1324804, XrefRangeStart = 1324796, XrefRangeEnd = 1324802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> UnmarshalArguments(Il2CppReferenceArray<Object> arguments, ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_UnmarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x00136F74 File Offset: 0x00135174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324821, RefRangeEnd = 1324822, XrefRangeStart = 1324804, XrefRangeEnd = 1324821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveLogicalCallContext(IMethodMessage msg, ref ArrayList serializeList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(serializeList);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_SaveLogicalCallContext_Protected_Void_IMethodMessage_byref_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			serializeList = ((intPtr4 == 0) ? null : new ArrayList(intPtr4));
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x00137008 File Offset: 0x00135208
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324825, RefRangeEnd = 1324827, XrefRangeStart = 1324822, XrefRangeEnd = 1324825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LogicalCallContext GetLogicalCallContext(ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMessageBase.NativeMethodInfoPtr_GetLogicalCallContext_Internal_LogicalCallContext_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr3) : null;
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x00137078 File Offset: 0x00135278
		// Note: this type is marked as 'beforefieldinit'.
		static CADMessageBase()
		{
			Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CADMessageBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr);
			CADMessageBase.NativeFieldInfoPtr__args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, "_args");
			CADMessageBase.NativeFieldInfoPtr__serializedArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, "_serializedArgs");
			CADMessageBase.NativeFieldInfoPtr__propertyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, "_propertyCount");
			CADMessageBase.NativeFieldInfoPtr__callContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, "_callContext");
			CADMessageBase.NativeFieldInfoPtr_serializedMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, "serializedMethod");
			CADMessageBase.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671086);
			CADMessageBase.NativeMethodInfoPtr_GetMethod_Internal_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671087);
			CADMessageBase.NativeMethodInfoPtr_GetSignature_Protected_Static_Il2CppReferenceArray_1_Type_MethodBase_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671088);
			CADMessageBase.NativeMethodInfoPtr_MarshalProperties_Internal_Static_Int32_IDictionary_byref_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671089);
			CADMessageBase.NativeMethodInfoPtr_UnmarshalProperties_Internal_Static_Void_IDictionary_Int32_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671090);
			CADMessageBase.NativeMethodInfoPtr_IsPossibleToIgnoreMarshal_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671091);
			CADMessageBase.NativeMethodInfoPtr_MarshalArgument_Protected_Object_Object_byref_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671092);
			CADMessageBase.NativeMethodInfoPtr_UnmarshalArgument_Protected_Object_Object_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671093);
			CADMessageBase.NativeMethodInfoPtr_MarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_byref_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671094);
			CADMessageBase.NativeMethodInfoPtr_UnmarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671095);
			CADMessageBase.NativeMethodInfoPtr_SaveLogicalCallContext_Protected_Void_IMethodMessage_byref_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671096);
			CADMessageBase.NativeMethodInfoPtr_GetLogicalCallContext_Internal_LogicalCallContext_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMessageBase>.NativeClassPtr, 100671097);
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x0000215C File Offset: 0x0000035C
		public CADMessageBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06003814 RID: 14356 RVA: 0x001371FC File Offset: 0x001353FC
		// (set) Token: 0x06003815 RID: 14357 RVA: 0x00137230 File Offset: 0x00135430
		public unsafe Il2CppReferenceArray<Object> _args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06003816 RID: 14358 RVA: 0x00137258 File Offset: 0x00135458
		// (set) Token: 0x06003817 RID: 14359 RVA: 0x0013728C File Offset: 0x0013548C
		public unsafe Il2CppStructArray<byte> _serializedArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__serializedArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__serializedArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06003818 RID: 14360 RVA: 0x001372B4 File Offset: 0x001354B4
		// (set) Token: 0x06003819 RID: 14361 RVA: 0x001372DC File Offset: 0x001354DC
		public unsafe int _propertyCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__propertyCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__propertyCount)) = value;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x0600381A RID: 14362 RVA: 0x00137300 File Offset: 0x00135500
		// (set) Token: 0x0600381B RID: 14363 RVA: 0x00137334 File Offset: 0x00135534
		public unsafe CADArgHolder _callContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__callContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CADArgHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr__callContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x0600381C RID: 14364 RVA: 0x0013735C File Offset: 0x0013555C
		// (set) Token: 0x0600381D RID: 14365 RVA: 0x00137390 File Offset: 0x00135590
		public unsafe Il2CppStructArray<byte> serializedMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr_serializedMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMessageBase.NativeFieldInfoPtr_serializedMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003025 RID: 12325
		private static readonly IntPtr NativeFieldInfoPtr__args;

		// Token: 0x04003026 RID: 12326
		private static readonly IntPtr NativeFieldInfoPtr__serializedArgs;

		// Token: 0x04003027 RID: 12327
		private static readonly IntPtr NativeFieldInfoPtr__propertyCount;

		// Token: 0x04003028 RID: 12328
		private static readonly IntPtr NativeFieldInfoPtr__callContext;

		// Token: 0x04003029 RID: 12329
		private static readonly IntPtr NativeFieldInfoPtr_serializedMethod;

		// Token: 0x0400302A RID: 12330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0;

		// Token: 0x0400302B RID: 12331
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Internal_MethodBase_0;

		// Token: 0x0400302C RID: 12332
		private static readonly IntPtr NativeMethodInfoPtr_GetSignature_Protected_Static_Il2CppReferenceArray_1_Type_MethodBase_Boolean_0;

		// Token: 0x0400302D RID: 12333
		private static readonly IntPtr NativeMethodInfoPtr_MarshalProperties_Internal_Static_Int32_IDictionary_byref_ArrayList_0;

		// Token: 0x0400302E RID: 12334
		private static readonly IntPtr NativeMethodInfoPtr_UnmarshalProperties_Internal_Static_Void_IDictionary_Int32_ArrayList_0;

		// Token: 0x0400302F RID: 12335
		private static readonly IntPtr NativeMethodInfoPtr_IsPossibleToIgnoreMarshal_Private_Static_Boolean_Object_0;

		// Token: 0x04003030 RID: 12336
		private static readonly IntPtr NativeMethodInfoPtr_MarshalArgument_Protected_Object_Object_byref_ArrayList_0;

		// Token: 0x04003031 RID: 12337
		private static readonly IntPtr NativeMethodInfoPtr_UnmarshalArgument_Protected_Object_Object_ArrayList_0;

		// Token: 0x04003032 RID: 12338
		private static readonly IntPtr NativeMethodInfoPtr_MarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_byref_ArrayList_0;

		// Token: 0x04003033 RID: 12339
		private static readonly IntPtr NativeMethodInfoPtr_UnmarshalArguments_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Object_ArrayList_0;

		// Token: 0x04003034 RID: 12340
		private static readonly IntPtr NativeMethodInfoPtr_SaveLogicalCallContext_Protected_Void_IMethodMessage_byref_ArrayList_0;

		// Token: 0x04003035 RID: 12341
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalCallContext_Internal_LogicalCallContext_ArrayList_0;
	}
}
