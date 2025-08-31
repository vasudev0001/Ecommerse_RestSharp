Feature: AddToCart

A short summary of the feature

@tag1 
Scenario Outline: Add a product to the cart
	Given Login to the application
	When create a request for product Add to cart button
	And Add product details to add a Add to cart "<dummyData>"
	Then Validate the Add to cart response status code <statusCode> and message "<message>"

Examples: 
| statusCode | message               | dummyData   |
| 200        | Product Added To Cart | dummy	   |

# This test is run by the NUnit data driven by using External Json Data. 
# dummyData is used only to match step definition file method signature with the feature file step.
