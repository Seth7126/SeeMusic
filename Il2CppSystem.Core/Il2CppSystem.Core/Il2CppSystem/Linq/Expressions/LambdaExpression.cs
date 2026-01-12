using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000FE RID: 254
	public class LambdaExpression : Expression
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x0003C710 File Offset: 0x0003A910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859395, RefRangeEnd = 859396, XrefRangeStart = 859390, XrefRangeEnd = 859395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LambdaExpression(Expression body)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0003C774 File Offset: 0x0003A974
		public unsafe override Type Type
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 647440, RefRangeEnd = 647474, XrefRangeStart = 647440, XrefRangeEnd = 647474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0003C7CC File Offset: 0x0003A9CC
		public unsafe virtual Type TypeCore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_get_TypeCore_Internal_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0003C830 File Offset: 0x0003AA30
		public unsafe virtual Type PublicType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_get_PublicType_Internal_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0003C894 File Offset: 0x0003AA94
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0003C8E4 File Offset: 0x0003AAE4
		public unsafe ReadOnlyCollection<ParameterExpression> Parameters
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 611654, RefRangeEnd = 611665, XrefRangeStart = 611654, XrefRangeEnd = 611665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_Parameters_Public_get_ReadOnlyCollection_1_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr3) : null;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0003C93C File Offset: 0x0003AB3C
		public unsafe string Name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 859396, RefRangeEnd = 859398, XrefRangeStart = 859396, XrefRangeEnd = 859396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0003C988 File Offset: 0x0003AB88
		public unsafe virtual string NameCore
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_get_NameCore_Internal_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0003C9E0 File Offset: 0x0003ABE0
		public unsafe Expression Body
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_Body_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0003CA38 File Offset: 0x0003AC38
		public unsafe Type ReturnType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 859411, RefRangeEnd = 859412, XrefRangeStart = 859398, XrefRangeEnd = 859411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_ReturnType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0003CA90 File Offset: 0x0003AC90
		public unsafe bool TailCall
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 859412, RefRangeEnd = 859413, XrefRangeStart = 859412, XrefRangeEnd = 859412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_get_TailCall_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0003CAE0 File Offset: 0x0003ACE0
		public unsafe virtual bool TailCallCore
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003CB3C File Offset: 0x0003AD3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859413, XrefRangeEnd = 859416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ReadOnlyCollection<ParameterExpression> GetOrMakeParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_GetOrMakeParameters_Internal_Virtual_New_ReadOnlyCollection_1_ParameterExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr3) : null;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0003CBA0 File Offset: 0x0003ADA0
		[CallerCount(0)]
		public unsafe virtual ParameterExpression System_Linq_Expressions_IParameterProvider_GetParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_GetParameter_Private_Virtual_Final_New_ParameterExpression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0003CC08 File Offset: 0x0003AE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859416, XrefRangeEnd = 859419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ParameterExpression GetParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_GetParameter_Internal_Virtual_New_ParameterExpression_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0003CC7C File Offset: 0x0003AE7C
		public unsafe virtual int System.Linq.Expressions.IParameterProvider.ParameterCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585527, RefRangeEnd = 585528, XrefRangeStart = 585527, XrefRangeEnd = 585528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_get_ParameterCount_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0003CCCC File Offset: 0x0003AECC
		public unsafe virtual int ParameterCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859419, XrefRangeEnd = 859422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LambdaExpression.NativeMethodInfoPtr_get_ParameterCount_Internal_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0003CD28 File Offset: 0x0003AF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859429, RefRangeEnd = 859430, XrefRangeStart = 859422, XrefRangeEnd = 859429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Delegate Compile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_Compile_Public_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003CD80 File Offset: 0x0003AF80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 859429, RefRangeEnd = 859430, XrefRangeStart = 859429, XrefRangeEnd = 859430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Delegate Compile(bool preferInterpretation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref preferInterpretation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LambdaExpression.NativeMethodInfoPtr_Compile_Public_Delegate_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003CDE8 File Offset: 0x0003AFE8
		// Note: this type is marked as 'beforefieldinit'.
		static LambdaExpression()
		{
			Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "LambdaExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr);
			LambdaExpression.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, "_body");
			LambdaExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664508);
			LambdaExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664509);
			LambdaExpression.NativeMethodInfoPtr_get_TypeCore_Internal_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664510);
			LambdaExpression.NativeMethodInfoPtr_get_PublicType_Internal_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664511);
			LambdaExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664512);
			LambdaExpression.NativeMethodInfoPtr_get_Parameters_Public_get_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664513);
			LambdaExpression.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664514);
			LambdaExpression.NativeMethodInfoPtr_get_NameCore_Internal_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664515);
			LambdaExpression.NativeMethodInfoPtr_get_Body_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664516);
			LambdaExpression.NativeMethodInfoPtr_get_ReturnType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664517);
			LambdaExpression.NativeMethodInfoPtr_get_TailCall_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664518);
			LambdaExpression.NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664519);
			LambdaExpression.NativeMethodInfoPtr_GetOrMakeParameters_Internal_Virtual_New_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664520);
			LambdaExpression.NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_GetParameter_Private_Virtual_Final_New_ParameterExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664521);
			LambdaExpression.NativeMethodInfoPtr_GetParameter_Internal_Virtual_New_ParameterExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664522);
			LambdaExpression.NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_get_ParameterCount_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664523);
			LambdaExpression.NativeMethodInfoPtr_get_ParameterCount_Internal_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664524);
			LambdaExpression.NativeMethodInfoPtr_Compile_Public_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664525);
			LambdaExpression.NativeMethodInfoPtr_Compile_Public_Delegate_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LambdaExpression>.NativeClassPtr, 100664526);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public LambdaExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0003CFA8 File Offset: 0x0003B1A8
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0003CFDC File Offset: 0x0003B1DC
		public unsafe Expression _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LambdaExpression.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LambdaExpression.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_0;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCore_Internal_Abstract_Virtual_New_get_Type_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_get_PublicType_Internal_Abstract_Virtual_New_get_Type_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_get_Parameters_Public_get_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_get_NameCore_Internal_Virtual_New_get_String_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_get_Body_Public_get_Expression_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_get_Type_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_get_TailCall_Public_get_Boolean_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_get_TailCallCore_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_GetOrMakeParameters_Internal_Virtual_New_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_GetParameter_Private_Virtual_Final_New_ParameterExpression_Int32_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_GetParameter_Internal_Virtual_New_ParameterExpression_Int32_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_System_Linq_Expressions_IParameterProvider_get_ParameterCount_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterCount_Internal_Virtual_New_get_Int32_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Public_Delegate_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Public_Delegate_Boolean_0;
	}
}
